using FactoryMonitoringAPI.DTOs.Dashboard;

namespace FactoryMonitoringAPI.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardSummaryResponseDto> GetSummaryAsync();

        Task<MachineReliabilityResponseDto?> GetMachineReliabilityAsync(
            int machineId,
            MachineReliabilityQueryParameters queryParameters);
    }
}
