using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.DTOs.Dashboard
{
    public class AlarmSeverityCountDto
    {
        public AlarmSeverity Severity { get; set; }

        public int Count { get; set; }
    }
}
