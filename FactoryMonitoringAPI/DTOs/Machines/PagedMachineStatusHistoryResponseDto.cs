namespace FactoryMonitoringAPI.DTOs.Machines
{
    public class PagedMachineStatusHistoryResponseDto
    {
        public List<MachineStatusHistoryResponseDto> Items { get; set; } = new();

        public int TotalCount { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalPages { get; set; }
    }
}
