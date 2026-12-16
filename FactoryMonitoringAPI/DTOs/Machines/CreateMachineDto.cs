using System.ComponentModel.DataAnnotations;

namespace FactoryMonitoringAPI.DTOs.Machines
{
    public class CreateMachineDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(100)]
        public string Location { get; set; } = string.Empty;
    }
}
