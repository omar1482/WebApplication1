using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.DTOs.Machines
{
    public class MachineStatusHistoryResponseDto
    {
        public int Id { get; set; }

        public int MachineId { get; set; }

        public MachineStatus? PreviousStatus { get; set; }

        public MachineStatus NewStatus { get; set; }

        public DateTime ChangedAt { get; set; }

        public string? Reason { get; set; }
    }
}
