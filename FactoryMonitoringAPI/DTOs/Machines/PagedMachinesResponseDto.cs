namespace FactoryMonitoringAPI.DTOs.Machines
{
    public class PagedMachinesResponseDto
    {
        public IReadOnlyList<MachineResponseDto> Items { get; set; } = Array.Empty<MachineResponseDto>();

        public int TotalCount { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalPages { get; set; }
    }
}
