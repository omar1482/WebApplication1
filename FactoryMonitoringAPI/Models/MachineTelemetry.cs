namespace FactoryMonitoringAPI.Models
{
    public class MachineTelemetry
    {
        public int Id { get; set; }

        public int MachineId { get; set; }

        public decimal Temperature { get; set; }

        public MachineStatus Status { get; set; }

        public DateTime RecordedAt { get; set; }

        public Machine Machine { get; set; } = null!;
    }
}
