using System.ComponentModel.DataAnnotations;

namespace FactoryMonitoringAPI.DTOs.Auth
{
    public class LoginRequestDto
    {
        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Password { get; set; } = string.Empty;
    }
}
