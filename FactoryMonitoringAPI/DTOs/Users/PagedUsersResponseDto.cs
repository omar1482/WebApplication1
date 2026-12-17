namespace FactoryMonitoringAPI.DTOs.Users
{
    public class PagedUsersResponseDto
    {
        public List<UserResponseDto> Items { get; set; } = new();

        public int TotalCount { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalPages { get; set; }
    }
}
