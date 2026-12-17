using FactoryMonitoringAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FactoryMonitoringAPI.DTOs.Dashboard;
using FactoryMonitoringAPI.Services.Interfaces;

namespace FactoryMonitoringAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var summary = await _dashboardService.GetSummaryAsync();

            return Ok(summary);
        }

        [HttpGet("machines/{id:int}/reliability")]
        public async Task<IActionResult> GetMachineReliability(
            int id,
            [FromQuery] MachineReliabilityQueryParameters queryParameters)
        {
            var reliability = await _dashboardService.GetMachineReliabilityAsync(id, queryParameters);

            if (reliability == null)
            {
                return NotFound();
            }

            return Ok(reliability);
        }
    }
}
