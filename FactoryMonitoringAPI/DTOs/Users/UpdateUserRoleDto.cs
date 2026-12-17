using System.ComponentModel.DataAnnotations;
using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.DTOs.Users
{
    public class UpdateUserRoleDto
    {
        [EnumDataType(typeof(UserRole))]
        public UserRole Role { get; set; }
    }
}
