using FactoryMonitoringAPI.DTOs.Auth;

namespace FactoryMonitoringAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
    }
}
