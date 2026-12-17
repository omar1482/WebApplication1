using System.ComponentModel.DataAnnotations;
using FactoryMonitoringAPI.DTOs.Users;

namespace FactoryMonitoringAPI.DTOs.Auth
{
    public class ChangePasswordRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [PasswordPolicy]
        public string NewPassword { get; set; } = string.Empty;
    }
}
