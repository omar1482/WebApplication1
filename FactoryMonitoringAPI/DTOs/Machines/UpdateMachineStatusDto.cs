using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.DTOs.Machines
{
    public class UpdateMachineStatusDto
    {
        [EnumDataType(typeof(MachineStatus))]
        public MachineStatus Status { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }
    }
}
