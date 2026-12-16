namespace FactoryMonitoringAPI.DTOs.Alarms
{
    public class PagedAlarmsResponseDto
    {
        public List<AlarmResponseDto> Items { get; set; } = new();

        public int TotalCount { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }
    }
}
