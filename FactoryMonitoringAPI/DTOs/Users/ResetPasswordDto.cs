using System.ComponentModel.DataAnnotations;

namespace FactoryMonitoringAPI.DTOs.Users
{
    public class ResetPasswordDto
    {
        [Required]
        [MaxLength(100)]
        [PasswordPolicy]
        public string NewPassword { get; set; } = string.Empty;
    }
}
