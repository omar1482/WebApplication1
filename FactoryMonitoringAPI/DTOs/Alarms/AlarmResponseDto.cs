using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.DTOs.Alarms
{
    public class AlarmResponseDto
    {
        public int Id { get; set; }

        public string AlarmCode { get; set; } = string.Empty;

        public int MachineId { get; set; }

        public string MachineName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public AlarmSeverity Severity { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? AcknowledgedAt { get; set; }

        public bool IsAcknowledged { get; set; }
    }
}
