using FactoryMonitoringAPI.DTOs.Plc;

namespace FactoryMonitoringAPI.Services.Interfaces
{
    public interface IMachineTelemetryService
    {
        Task<PagedMachineTelemetryResponseDto?> GetMachineTelemetryAsync(
            int machineId,
            DateTime fromUtc,
            DateTime toUtc,
            int page,
            int pageSize,
            CancellationToken cancellationToken);
    }
}
