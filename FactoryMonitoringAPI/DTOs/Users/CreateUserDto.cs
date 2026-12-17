using System.ComponentModel.DataAnnotations;
using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.DTOs.Users
{
    public class CreateUserDto
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        [RegularExpression("^[A-Za-z0-9._-]+$")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [PasswordPolicy]
        public string Password { get; set; } = string.Empty;

        [EnumDataType(typeof(UserRole))]
        public UserRole Role { get; set; }
    }
}
