using FactoryMonitoringAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace FactoryMonitoringAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class DatabaseTestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DatabaseTestController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("connection")]
        public async Task<IActionResult> TestConnection()
        {
            bool isConnected = await _context.Database.CanConnectAsync();

            if (isConnected)
            {
                return Ok("Successfully connected to FactoryMonitoringDB!");
            }

            return StatusCode(500, "Database connection failed.");
        }
    }
}