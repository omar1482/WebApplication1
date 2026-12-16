using System.ComponentModel.DataAnnotations;

namespace FactoryMonitoringAPI.Models
{
    public class Machine
    {
        public int Id { get; set; } 

        [Required] // PRimary key is required
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(100)]
        public string Location { get; set; } = string.Empty;

        public MachineStatus Status { get; set; } = MachineStatus.Stopped;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<MachineStatusHistory> StatusHistory { get; set; } = new List<MachineStatusHistory>();

        public ICollection<Alarm> Alarms { get; set; } = new List<Alarm>();

        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}