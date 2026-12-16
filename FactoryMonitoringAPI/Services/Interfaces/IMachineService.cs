using FactoryMonitoringAPI.DTOs.Machines;

using FactoryMonitoringAPI.DTOs.Machines;

namespace FactoryMonitoringAPI.Services.Interfaces
{
    public interface IMachineService
    {
        Task<PagedMachinesResponseDto> GetAllMachinesAsync(MachineQueryParameters parameters);

        Task<MachineResponseDto?> GetMachineByIdAsync(int id);

        Task<MachineResponseDto> CreateMachineAsync(CreateMachineDto machineDto);

        Task<MachineResponseDto?> UpdateMachineAsync(int id, UpdateMachineDto machineDto);

        Task<bool> DeleteMachineAsync(int id);

        Task<MachineResponseDto?> UpdateMachineStatusAsync(int id, UpdateMachineStatusDto statusDto);

        Task<PagedMachineStatusHistoryResponseDto?> GetMachineStatusHistoryAsync(
            int machineId,
            MachineStatusHistoryQueryParameters parameters);

        Task<PagedMachineStatusHistoryResponseDto> GetAllMachineStatusHistoryAsync(
            MachineStatusHistoryQueryParameters parameters);
    }
}
