using FactoryMonitoringAPI.DTOs.Auth;
using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.Services.Interfaces
{
    public interface ITokenService
    {
        LoginResponseDto CreateToken(User user);
    }
}
