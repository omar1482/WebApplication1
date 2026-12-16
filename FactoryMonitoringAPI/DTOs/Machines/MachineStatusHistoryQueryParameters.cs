using System.ComponentModel.DataAnnotations;
using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.DTOs.Machines
{
    public class MachineStatusHistoryQueryParameters
    {
        public int? MachineId { get; set; }

        [EnumDataType(typeof(MachineStatus))]
        public MachineStatus? Status { get; set; }

        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;

        public string? SortBy { get; set; } = "ChangedAt";

        public bool SortDescending { get; set; } = true;
    }
}
