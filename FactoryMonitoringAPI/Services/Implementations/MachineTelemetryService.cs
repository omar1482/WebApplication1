using FactoryMonitoringAPI.Data;
using FactoryMonitoringAPI.DTOs.Plc;
using FactoryMonitoringAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FactoryMonitoringAPI.Services.Implementations
{
    public class MachineTelemetryService : IMachineTelemetryService
    {
        private readonly ApplicationDbContext _context;

        public MachineTelemetryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedMachineTelemetryResponseDto?> GetMachineTelemetryAsync(
            int machineId,
            DateTime fromUtc,
            DateTime toUtc,
            int page,
            int pageSize,
            CancellationToken cancellationToken)
        {
            var machineExists = await _context.Machines
                .AsNoTracking()
                .AnyAsync(machine => machine.Id == machineId, cancellationToken);
            if (!machineExists)
            {
                return null;
            }

            var query = _context.MachineTelemetry
                .AsNoTracking()
                .Where(telemetry =>
                    telemetry.MachineId == machineId &&
                    telemetry.RecordedAt >= fromUtc &&
                    telemetry.RecordedAt <= toUtc);
            var totalCount = await query.CountAsync(cancellationToken);
            var skip = (int)Math.Min(((long)page - 1) * pageSize, int.MaxValue);
            var records = await query
                .OrderByDescending(telemetry => telemetry.RecordedAt)
                .ThenByDescending(telemetry => telemetry.Id)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
            var items = records.Select(telemetry => new MachineTelemetryItemDto
            {
                Id = telemetry.Id,
                MachineId = telemetry.MachineId,
                Temperature = telemetry.Temperature,
                Status = telemetry.Status,
                RecordedAt = DateTime.SpecifyKind(telemetry.RecordedAt, DateTimeKind.Utc)
            }).ToArray();

            return new PagedMachineTelemetryResponseDto
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
