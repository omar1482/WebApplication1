namespace FactoryMonitoringAPI.DTOs.Dashboard
{
    public class DashboardSummaryResponseDto
    {
        public int TotalMachines { get; set; }

        public List<MachineStatusCountDto> MachinesByStatus { get; set; } = new();

        public int ActiveAlarms { get; set; }

        public List<AlarmSeverityCountDto> ActiveAlarmsBySeverity { get; set; } = new();

        public DateTime GeneratedAt { get; set; }
    }
}
