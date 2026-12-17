using System.Linq.Expressions;
using FactoryMonitoringAPI.Data;
using FactoryMonitoringAPI.DTOs.Auth;
using FactoryMonitoringAPI.DTOs.Users;
using FactoryMonitoringAPI.Exceptions;
using FactoryMonitoringAPI.Models;
using FactoryMonitoringAPI.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FactoryMonitoringAPI.Services.Implementations
{
    public class UserService : IUserService
    {
        private const string UsernameIndexName = "IX_Users_Username";

        private static readonly Expression<Func<User, UserResponseDto>> UserProjection = user => new UserResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role.ToString(),
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt
        };

        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(ApplicationDbContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<PagedUsersResponseDto> GetUsersAsync(UserQueryParameters parameters)
        {
            var query = _context.Users.AsNoTracking();
            var totalCount = await query.CountAsync();
            var skip = (int)Math.Min(((long)parameters.PageNumber - 1) * parameters.PageSize, int.MaxValue);
            var users = await query
                .OrderBy(user => user.Username)
                .ThenBy(user => user.Id)
                .Skip(skip)
                .Take(parameters.PageSize)
                .Select(UserProjection)
                .ToListAsync();

            return new PagedUsersResponseDto
            {
                Items = users,
                TotalCount = totalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)parameters.PageSize)
            };
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(int id)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(user => user.Id == id)
                .Select(UserProjection)
                .FirstOrDefaultAsync();
        }

        public async Task<UserResponseDto> CreateUserAsync(CreateUserDto request)
        {
            if (await _context.Users.AnyAsync(user => user.Username == request.Username))
            {
                throw new UserManagementConflictException("The username is already in use.");
            }

            var user = new User
            {
                Username = request.Username,
                Role = request.Role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            _context.Users.Add(user);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException exception) when (IsUsernameUniqueViolation(exception))
            {
                throw new UserManagementConflictException("The username is already in use.");
            }

            return MapToResponse(user);
        }

        public async Task<UserResponseDto?> UpdateUserRoleAsync(
            int id,
            UpdateUserRoleDto request,
            int currentUserId)
        {
            var user = await _context.Users.FindAsync(id);
            if (user is null)
            {
                return null;
            }

            if (id == currentUserId)
            {
                throw new UserManagementConflictException("An administrator cannot change their own role.");
            }

            if (user.Role == UserRole.Admin && request.Role != UserRole.Admin)
            {
                await EnsureNotLastActiveAdminAsync(user.Id);
            }

            user.Role = request.Role;
            await _context.SaveChangesAsync();
            return MapToResponse(user);
        }

        public async Task<UserResponseDto?> UpdateUserActiveAsync(
            int id,
            UpdateUserActiveDto request,
            int currentUserId)
        {
            var user = await _context.Users.FindAsync(id);
            if (user is null)
            {
                return null;
            }

            if (id == currentUserId && !request.IsActive)
            {
                throw new UserManagementConflictException("An administrator cannot deactivate themselves.");
            }

            if (user.IsActive && !request.IsActive && user.Role == UserRole.Admin)
            {
                await EnsureNotLastActiveAdminAsync(user.Id);
            }

            user.IsActive = request.IsActive;
            await _context.SaveChangesAsync();
            return MapToResponse(user);
        }

        public async Task<bool?> ResetPasswordAsync(int id, ResetPasswordDto request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user is null)
            {
                return null;
            }

            user.PasswordHash = _passwordHasher.HashPassword(user, request.NewPassword);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task EnsureNotLastActiveAdminAsync(int excludedUserId)
        {
            var activeAdminCount = await _context.Users
                .CountAsync(user =>
                    user.Role == UserRole.Admin &&
                    user.IsActive &&
                    user.Id != excludedUserId);

            if (activeAdminCount == 0)
            {
                throw new UserManagementConflictException("The last active administrator cannot be changed or deactivated.");
            }
        }

        private static bool IsUsernameUniqueViolation(DbUpdateException exception)
        {
            for (Exception? current = exception; current is not null; current = current.InnerException)
            {
                if (current is SqlException sqlException)
                {
                    foreach (SqlError error in sqlException.Errors)
                    {
                        if ((error.Number == 2601 || error.Number == 2627) &&
                            error.Message.Contains(UsernameIndexName, StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static UserResponseDto MapToResponse(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Role = user.Role.ToString(),
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt
            };
        }
    }
}
