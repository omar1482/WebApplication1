using FactoryMonitoringAPI.DTOs.Alarms;

namespace FactoryMonitoringAPI.Services.Interfaces
{
    public interface IAlarmService
    {
        Task<PagedAlarmsResponseDto> GetAlarmsAsync(AlarmQueryParameters parameters);

        Task<AlarmResponseDto?> GetAlarmByIdAsync(int id);

        Task<PagedAlarmsResponseDto?> GetMachineAlarmsAsync(int machineId, AlarmQueryParameters parameters);

        Task<AlarmResponseDto?> AcknowledgeAlarmAsync(int id);
    }
}
