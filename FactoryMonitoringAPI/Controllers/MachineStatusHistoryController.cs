using FactoryMonitoringAPI.DTOs.Machines;
using FactoryMonitoringAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FactoryMonitoringAPI.Controllers
{
    [ApiController]
    [Route("api/MachineStatusHistory")]
    public class MachineStatusHistoryController : ControllerBase
    {
        private readonly IMachineService _machineService;

        public MachineStatusHistoryController(IMachineService machineService)
        {
            _machineService = machineService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMachineStatusHistory(
            [FromQuery] MachineStatusHistoryQueryParameters queryParameters)
        {
            var history = await _machineService.GetAllMachineStatusHistoryAsync(queryParameters);

            return Ok(history);
        }
    }
}
