namespace FactoryMonitoringAPI.DTOs.Auth
{
    public class CurrentUserResponseDto
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }
}
