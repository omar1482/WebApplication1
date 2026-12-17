using System.Security.Claims;
using FactoryMonitoringAPI.DTOs.Auth;
using FactoryMonitoringAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryMonitoringAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var response = await _authService.LoginAsync(request);

            if (response is null)
            {
                return Unauthorized(new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Authentication failed.",
                    Detail = "Invalid username or password."
                });
            }

            return Ok(response);
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult GetCurrentUser()
        {
            var idValue = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            var username = User.FindFirstValue("unique_name") ?? User.Identity?.Name;
            var role = User.FindFirstValue("role") ?? User.FindFirstValue(ClaimTypes.Role);

            if (!int.TryParse(idValue, out var id) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(role))
            {
                return Unauthorized();
            }

            return Ok(new CurrentUserResponseDto
            {
                Id = id,
                Username = username,
                Role = role
            });
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequestDto request)
        {
            var userIdValue = User.FindFirstValue("sub");
            if (!int.TryParse(userIdValue, out var userId))
            {
                return Unauthorized();
            }

            var changed = await _authService.ChangePasswordAsync(userId, request);
            if (!changed)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Password change failed.",
                    Detail = "The current password is incorrect."
                });
            }

            return NoContent();
        }
    }
}
