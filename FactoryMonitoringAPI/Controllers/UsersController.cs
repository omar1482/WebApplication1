using System.Security.Claims;
using FactoryMonitoringAPI.DTOs.Users;
using FactoryMonitoringAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FactoryMonitoringAPI.Controllers
{
    [ApiController]
    [Authorize(Policy = "AdminOnly")]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] UserQueryParameters parameters)
        {
            return Ok(await _userService.GetUsersAsync(parameters));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto request)
        {
            var user = await _userService.CreateUserAsync(request);
            return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
        }

        [HttpPatch("{id:int}/role")]
        public async Task<IActionResult> UpdateRole(int id, UpdateUserRoleDto request)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId is null)
            {
                return Unauthorized();
            }

            var user = await _userService.UpdateUserRoleAsync(id, request, currentUserId.Value);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPatch("{id:int}/active")]
        public async Task<IActionResult> UpdateActive(int id, UpdateUserActiveDto request)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId is null)
            {
                return Unauthorized();
            }

            var user = await _userService.UpdateUserActiveAsync(id, request, currentUserId.Value);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPatch("{id:int}/password")]
        public async Task<IActionResult> ResetPassword(int id, ResetPasswordDto request)
        {
            var result = await _userService.ResetPasswordAsync(id, request);
            return result is null ? NotFound() : NoContent();
        }

        private int? GetCurrentUserId()
        {
            return int.TryParse(User.FindFirstValue("sub"), out var id) ? id : null;
        }
    }
}
