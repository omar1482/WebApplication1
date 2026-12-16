using FactoryMonitoringAPI.Data;
using FactoryMonitoringAPI.DTOs.Dashboard;
using FactoryMonitoringAPI.Models;
using FactoryMonitoringAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FactoryMonitoringAPI.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummaryResponseDto> GetSummaryAsync()
        {
            var machineStatusGroups = await _context.Machines
                .AsNoTracking()
                .GroupBy(machine => machine.Status)
                .Select(group => new
                {
                    Status = group.Key,
                    Count = group.Count()
                })
                .ToListAsync();

            var activeAlarmSeverityGroups = await _context.Alarms
                .AsNoTracking()
                .Where(alarm => !alarm.IsAcknowledged)
                .GroupBy(alarm => alarm.Severity)
                .Select(group => new
                {
                    Severity = group.Key,
                    Count = group.Count()
                })
                .ToListAsync();

            var machinesByStatus = Enum.GetValues<MachineStatus>()
                .Select(status => new MachineStatusCountDto
                {
                    Status = status,
                    Count = machineStatusGroups.FirstOrDefault(group => group.Status == status)?.Count ?? 0
                })
                .ToList();

            var activeAlarmsBySeverity = Enum.GetValues<AlarmSeverity>()
                .Select(severity => new AlarmSeverityCountDto
                {
                    Severity = severity,
                    Count = activeAlarmSeverityGroups.FirstOrDefault(group => group.Severity == severity)?.Count ?? 0
                })
                .ToList();

            return new DashboardSummaryResponseDto
            {
                TotalMachines = machinesByStatus.Sum(item => item.Count),
                MachinesByStatus = machinesByStatus,
                ActiveAlarms = activeAlarmsBySeverity.Sum(item => item.Count),
                ActiveAlarmsBySeverity = activeAlarmsBySeverity,
                GeneratedAt = DateTime.UtcNow
            };
        }

        public async Task<MachineReliabilityResponseDto?> GetMachineReliabilityAsync(
            int machineId,
            MachineReliabilityQueryParameters queryParameters)
        {
            var to = NormalizeToUtc(queryParameters.To ?? DateTime.UtcNow);
            var from = NormalizeToUtc(queryParameters.From ?? to.AddDays(-30));

            var machine = await _context.Machines
                .AsNoTracking()
                .Where(item => item.Id == machineId)
                .Select(item => new { item.Name })
                .FirstOrDefaultAsync();

            if (machine == null)
            {
                return null;
            }

            var previousRecord = await _context.MachineStatusHistories
                .AsNoTracking()
                .Where(history => history.MachineId == machineId && history.ChangedAt < from)
                .OrderByDescending(history => history.ChangedAt)
                .ThenByDescending(history => history.Id)
                .Select(history => new
                {
                    history.Id,
                    history.PreviousStatus,
                    history.NewStatus,
                    history.ChangedAt
                })
                .FirstOrDefaultAsync();

            var windowRecords = await _context.MachineStatusHistories
                .AsNoTracking()
                .Where(history =>
                    history.MachineId == machineId &&
                    history.ChangedAt >= from &&
                    history.ChangedAt <= to)
                .OrderBy(history => history.ChangedAt)
                .ThenBy(history => history.Id)
                .Select(history => new
                {
                    history.Id,
                    history.PreviousStatus,
                    history.NewStatus,
                    history.ChangedAt
                })
                .ToListAsync();

            var orderedRecords = windowRecords
                .Select(history => new HistoryPoint(
                    history.Id,
                    history.PreviousStatus,
                    history.NewStatus,
                    history.ChangedAt))
                .ToList();

            var lastRecordBeforeFrom = previousRecord == null
                ? null
                : new HistoryPoint(
                    previousRecord.Id,
                    previousRecord.PreviousStatus,
                    previousRecord.NewStatus,
                    previousRecord.ChangedAt);

            return CalculateReliability(
                machineId,
                machine.Name,
                from,
                to,
                lastRecordBeforeFrom,
                orderedRecords);
        }

        private static MachineReliabilityResponseDto CalculateReliability(
            int machineId,
            string machineName,
            DateTime from,
            DateTime to,
            HistoryPoint? lastRecordBeforeFrom,
            IReadOnlyList<HistoryPoint> orderedRecords)
        {
            if (lastRecordBeforeFrom == null && orderedRecords.Count == 0)
            {
                return new MachineReliabilityResponseDto
                {
                    MachineId = machineId,
                    MachineName = machineName,
                    From = from,
                    To = to
                };
            }

            var observationStart = lastRecordBeforeFrom != null
                ? from
                : Max(from, orderedRecords[0].ChangedAt);
            var currentStatus = lastRecordBeforeFrom?.NewStatus
                ?? orderedRecords[0].PreviousStatus
                ?? orderedRecords[0].NewStatus;
            var cursor = observationStart;
            DateTime? faultStart = currentStatus == MachineStatus.Fault
                ? observationStart
                : null;
            var hoursByStatus = Enum.GetValues<MachineStatus>()
                .ToDictionary(status => status, _ => 0d);
            var completedFaultDurations = new List<double>();
            var failureCount = 0;

            foreach (var record in orderedRecords)
            {
                var elapsedHours = (record.ChangedAt - cursor).TotalHours;
                if (elapsedHours > 0)
                {
                    hoursByStatus[currentStatus] += elapsedHours;
                }

                if (record.NewStatus == MachineStatus.Fault &&
                    record.PreviousStatus.HasValue &&
                    record.PreviousStatus.Value != MachineStatus.Fault &&
                    record.PreviousStatus.Value != record.NewStatus)
                {
                    failureCount++;
                }

                if (currentStatus != record.NewStatus)
                {
                    if (currentStatus == MachineStatus.Fault)
                    {
                        var faultPeriodStart = faultStart ?? cursor;
                        completedFaultDurations.Add(
                            Math.Max(0, (record.ChangedAt - faultPeriodStart).TotalHours));
                        faultStart = null;
                    }

                    if (record.NewStatus == MachineStatus.Fault)
                    {
                        faultStart = record.ChangedAt;
                    }

                    currentStatus = record.NewStatus;
                }
                else if (currentStatus == MachineStatus.Fault && faultStart == null)
                {
                    faultStart = cursor;
                }

                cursor = record.ChangedAt;
            }

            var remainingHours = (to - cursor).TotalHours;
            if (remainingHours > 0)
            {
                hoursByStatus[currentStatus] += remainingHours;
            }

            var observedHours = (to - observationStart).TotalHours;
            var runningHours = hoursByStatus[MachineStatus.Running];
            var stoppedHours = hoursByStatus[MachineStatus.Stopped];
            var maintenanceHours = hoursByStatus[MachineStatus.Maintenance];
            var faultHours = hoursByStatus[MachineStatus.Fault];

            return new MachineReliabilityResponseDto
            {
                MachineId = machineId,
                MachineName = machineName,
                From = from,
                To = to,
                ObservedHours = RoundHours(observedHours),
                RunningHours = RoundHours(runningHours),
                StoppedHours = RoundHours(stoppedHours),
                MaintenanceHours = RoundHours(maintenanceHours),
                FaultHours = RoundHours(faultHours),
                AvailabilityPercent = observedHours > 0
                    ? RoundHours(runningHours / observedHours * 100)
                    : null,
                FailureCount = failureCount,
                MttrHours = completedFaultDurations.Count > 0
                    ? RoundHours(completedFaultDurations.Average())
                    : null,
                MtbfHours = failureCount > 0
                    ? RoundHours(runningHours / failureCount)
                    : null,
                IsCurrentlyFaulted = currentStatus == MachineStatus.Fault
            };
        }

        private static DateTime NormalizeToUtc(DateTime value)
        {
            return value.Kind switch
            {
                DateTimeKind.Utc => value,
                DateTimeKind.Local => value.ToUniversalTime(),
                _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
            };
        }

        private static DateTime Max(DateTime first, DateTime second)
        {
            return first >= second ? first : second;
        }

        private static double RoundHours(double hours)
        {
            return Math.Round(hours, 2, MidpointRounding.AwayFromZero);
        }

        private sealed record HistoryPoint(
            int Id,
            MachineStatus? PreviousStatus,
            MachineStatus NewStatus,
            DateTime ChangedAt);
    }
}
