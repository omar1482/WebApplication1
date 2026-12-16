using System.Linq.Expressions;
using FactoryMonitoringAPI.Data;
using FactoryMonitoringAPI.DTOs.Alarms;
using FactoryMonitoringAPI.Exceptions;
using FactoryMonitoringAPI.Models;
using FactoryMonitoringAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FactoryMonitoringAPI.Services.Implementations
{
    public class AlarmService : IAlarmService
    {
        private static readonly Expression<Func<Alarm, AlarmResponseDto>> AlarmProjection = alarm => new AlarmResponseDto
        {
            Id = alarm.Id,
            AlarmCode = alarm.AlarmCode,
            MachineId = alarm.MachineId,
            MachineName = alarm.Machine.Name,
            Description = alarm.Description,
            Severity = alarm.Severity,
            CreatedAt = alarm.CreatedAt,
            AcknowledgedAt = alarm.AcknowledgedAt,
            IsAcknowledged = alarm.IsAcknowledged
        };

        private readonly ApplicationDbContext _context;

        public AlarmService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedAlarmsResponseDto> GetAlarmsAsync(AlarmQueryParameters parameters)
        {
            var query = ApplyFilters(_context.Alarms.AsNoTracking(), parameters);

            return await CreateAlarmPageAsync(query, parameters);
        }

        public async Task<AlarmResponseDto?> GetAlarmByIdAsync(int id)
        {
            return await _context.Alarms
                .AsNoTracking()
                .Where(alarm => alarm.Id == id)
                .Select(AlarmProjection)
                .FirstOrDefaultAsync();
        }

        public async Task<PagedAlarmsResponseDto?> GetMachineAlarmsAsync(
            int machineId,
            AlarmQueryParameters parameters)
        {
            var machineExists = await _context.Machines
                .AsNoTracking()
                .AnyAsync(machine => machine.Id == machineId);

            if (!machineExists)
            {
                return null;
            }

            var query = _context.Alarms
                .AsNoTracking()
                .Where(alarm => alarm.MachineId == machineId);

            query = ApplyFilters(query, parameters);

            return await CreateAlarmPageAsync(query, parameters);
        }

        public async Task<AlarmResponseDto?> AcknowledgeAlarmAsync(int id)
        {
            var alarm = await _context.Alarms
                .FirstOrDefaultAsync(alarm => alarm.Id == id);

            if (alarm is null)
            {
                return null;
            }

            if (alarm.IsAcknowledged)
            {
                throw new AlarmAlreadyAcknowledgedException();
            }

            alarm.IsAcknowledged = true;
            alarm.AcknowledgedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await _context.Alarms
                .AsNoTracking()
                .Where(currentAlarm => currentAlarm.Id == id)
                .Select(AlarmProjection)
                .FirstAsync();
        }

        private static IQueryable<Alarm> ApplyFilters(
            IQueryable<Alarm> query,
            AlarmQueryParameters parameters)
        {
            if (parameters.MachineId.HasValue)
            {
                query = query.Where(alarm => alarm.MachineId == parameters.MachineId.Value);
            }

            if (parameters.Severity.HasValue)
            {
                query = query.Where(alarm => alarm.Severity == parameters.Severity.Value);
            }

            if (parameters.IsAcknowledged.HasValue)
            {
                query = query.Where(alarm => alarm.IsAcknowledged == parameters.IsAcknowledged.Value);
            }

            if (parameters.From.HasValue)
            {
                query = query.Where(alarm => alarm.CreatedAt >= parameters.From.Value);
            }

            if (parameters.To.HasValue)
            {
                query = query.Where(alarm => alarm.CreatedAt <= parameters.To.Value);
            }

            return query;
        }

        private static async Task<PagedAlarmsResponseDto> CreateAlarmPageAsync(
            IQueryable<Alarm> query,
            AlarmQueryParameters parameters)
        {
            var totalCount = await query.CountAsync();
            var orderedQuery = string.Equals(
                parameters.SortDirection,
                "asc",
                StringComparison.OrdinalIgnoreCase)
                ? query.OrderBy(alarm => alarm.CreatedAt).ThenBy(alarm => alarm.Id)
                : query.OrderByDescending(alarm => alarm.CreatedAt).ThenBy(alarm => alarm.Id);

            var skip = (int)Math.Min(((long)parameters.PageNumber - 1) * parameters.PageSize, int.MaxValue);
            var items = await orderedQuery
                .Select(AlarmProjection)
                .Skip(skip)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedAlarmsResponseDto
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }
    }
}
