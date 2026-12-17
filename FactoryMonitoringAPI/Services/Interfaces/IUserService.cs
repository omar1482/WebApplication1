using FactoryMonitoringAPI.DTOs.Users;

namespace FactoryMonitoringAPI.Services.Interfaces
{
    public interface IUserService
    {
        Task<PagedUsersResponseDto> GetUsersAsync(UserQueryParameters parameters);

        Task<UserResponseDto?> GetUserByIdAsync(int id);

        Task<UserResponseDto> CreateUserAsync(CreateUserDto request);

        Task<UserResponseDto?> UpdateUserRoleAsync(int id, UpdateUserRoleDto request, int currentUserId);

        Task<UserResponseDto?> UpdateUserActiveAsync(int id, UpdateUserActiveDto request, int currentUserId);

        Task<bool?> ResetPasswordAsync(int id, ResetPasswordDto request);

    }
}
