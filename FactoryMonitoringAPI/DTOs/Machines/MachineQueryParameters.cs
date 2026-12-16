using System.ComponentModel.DataAnnotations;
using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.DTOs.Machines
{
    public class MachineQueryParameters
    {
        public string? Search { get; set; }

        [EnumDataType(typeof(MachineStatus))]
        public MachineStatus? Status { get; set; }

        public string? Location { get; set; }

        public string? SortBy { get; set; } = "CreatedAt";

        public bool SortDescending { get; set; } = true;

        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
    }
}
