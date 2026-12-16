namespace FactoryMonitoringAPI.DTOs.Dashboard
{
    public class MachineReliabilityResponseDto
    {
        public int MachineId { get; set; }

        public string MachineName { get; set; } = string.Empty;

        public DateTime From { get; set; }

        public DateTime To { get; set; }

        public double ObservedHours { get; set; }

        public double RunningHours { get; set; }

        public double StoppedHours { get; set; }

        public double MaintenanceHours { get; set; }

        public double FaultHours { get; set; }

        public double? AvailabilityPercent { get; set; }

        public int FailureCount { get; set; }

        public double? MttrHours { get; set; }

        public double? MtbfHours { get; set; }

        public bool IsCurrentlyFaulted { get; set; }
    }
}
