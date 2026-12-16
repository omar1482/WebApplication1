using System.ComponentModel.DataAnnotations;

namespace FactoryMonitoringAPI.Models
{
    public class Alarm
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string AlarmCode { get; set; } = string.Empty;

        public int MachineId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public AlarmSeverity Severity { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? AcknowledgedAt { get; set; }

        public bool IsAcknowledged { get; set; }

        public Machine Machine { get; set; } = null!;
    }
}
