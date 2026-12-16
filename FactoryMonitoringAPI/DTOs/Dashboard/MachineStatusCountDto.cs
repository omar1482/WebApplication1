using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.DTOs.Dashboard
{
    public class MachineStatusCountDto
    {
        public MachineStatus Status { get; set; }

        public int Count { get; set; }
    }
}
