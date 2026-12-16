using System.ComponentModel.DataAnnotations;

namespace FactoryMonitoringAPI.Models
{
    public class MachineStatusHistory
    {
        public int Id { get; set; }

        public int MachineId { get; set; }

        public MachineStatus? PreviousStatus { get; set; }

        public MachineStatus NewStatus { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string? Reason { get; set; }

        public Machine Machine { get; set; } = null!;
    }
}
