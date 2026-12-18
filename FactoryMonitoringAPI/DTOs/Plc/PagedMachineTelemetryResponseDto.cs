using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.DTOs.Plc
{
    public class PagedMachineTelemetryResponseDto
    {
        public IReadOnlyCollection<MachineTelemetryItemDto> Items { get; set; } = Array.Empty<MachineTelemetryItemDto>();

        public int TotalCount { get; set; }

        public int Page { get; set; }

        public int PageSize { get; set; }
    }

    public class MachineTelemetryItemDto
    {
        public int Id { get; set; }

        public int MachineId { get; set; }

        public decimal Temperature { get; set; }

        public MachineStatus Status { get; set; }

        public DateTime RecordedAt { get; set; }
    }
}
