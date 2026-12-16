using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.DTOs.Machines
{
    public class MachineResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string Location { get; set; } = string.Empty;

        public MachineStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
