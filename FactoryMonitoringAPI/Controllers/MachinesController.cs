using FactoryMonitoringAPI.Data;
using Microsoft.AspNetCore.Mvc;
using FactoryMonitoringAPI.DTOs.Alarms;
using FactoryMonitoringAPI.DTOs.Machines;
using FactoryMonitoringAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using FactoryMonitoringAPI.DTOs.Plc;

namespace FactoryMonitoringAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class MachinesController : ControllerBase
    {
        private readonly IMachineService _machineService;
        private readonly IAlarmService _alarmService;
        private readonly IMachineTelemetryService _telemetryService;

        public MachinesController(
            IMachineService machineService,
            IAlarmService alarmService,
            IMachineTelemetryService telemetryService)
        {
            _machineService = machineService;
            _alarmService = alarmService;
            _telemetryService = telemetryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMachines([FromQuery] MachineQueryParameters queryParameters)
        {
            var machines = await _machineService.GetAllMachinesAsync(queryParameters);

            return Ok(machines);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMachineById(int id)
        {
            var machine = await _machineService.GetMachineByIdAsync(id);

            if (machine is null)
            {
                return NotFound();
            }

            return Ok(machine);
        }

        [HttpGet("{id:int}/status-history")]
        public async Task<IActionResult> GetMachineStatusHistory(
            int id,
            [FromQuery] MachineStatusHistoryQueryParameters queryParameters)
        {
            var history = await _machineService.GetMachineStatusHistoryAsync(id, queryParameters);

            if (history is null)
            {
                return NotFound();
            }

            return Ok(history);
        }

        [HttpGet("{id:int}/alarms")]
        public async Task<IActionResult> GetMachineAlarms(
            int id,
            [FromQuery] AlarmQueryParameters queryParameters)
        {
            var alarms = await _alarmService.GetMachineAlarmsAsync(id, queryParameters);

            if (alarms is null)
            {
                return NotFound();
            }

            return Ok(alarms);
        }

        [HttpGet("{id:int}/telemetry")]
        public async Task<IActionResult> GetMachineTelemetry(
            int id,
            [FromQuery] DateTimeOffset? from,
            [FromQuery] DateTimeOffset? to,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50,
            CancellationToken cancellationToken = default)
        {
            if (page < 1 || pageSize is < 1 or > 200)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid telemetry query.",
                    detail: "Page must be positive and pageSize must be between 1 and 200.");
            }

            var toUtc = to?.UtcDateTime ?? DateTime.UtcNow;
            var fromUtc = from?.UtcDateTime ?? toUtc.AddHours(-24);
            if (fromUtc > toUtc)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid telemetry time range.",
                    detail: "The from value must be earlier than or equal to the to value.");
            }

            if (toUtc - fromUtc > TimeSpan.FromDays(7))
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid telemetry time range.",
                    detail: "Telemetry queries cannot span more than seven days.");
            }

            var telemetry = await _telemetryService.GetMachineTelemetryAsync(
                id,
                fromUtc,
                toUtc,
                page,
                pageSize,
                cancellationToken);
            if (telemetry is null)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Machine not found.",
                    detail: "The requested machine does not exist.");
            }

            return Ok(telemetry);
        }

        [HttpPost]
        [Authorize(Policy = "CanManageMachines")]
        public async Task<IActionResult> CreateMachine(CreateMachineDto machineDto)
        {
            var machine = await _machineService.CreateMachineAsync(machineDto);

            return CreatedAtAction(nameof(GetMachineById), new { id = machine.Id }, machine);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "CanManageMachines")]
        public async Task<IActionResult> UpdateMachine(int id, UpdateMachineDto machineDto)
        {
            var machine = await _machineService.UpdateMachineAsync(id, machineDto);

            if (machine is null)
            {
                return NotFound();
            }

            return Ok(machine);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteMachine(int id)
        {
            var deleted = await _machineService.DeleteMachineAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPatch("{id:int}/status")]
        [Authorize(Policy = "CanOperate")]
        public async Task<IActionResult> UpdateMachineStatus(int id, UpdateMachineStatusDto statusDto)
        {
            var machine = await _machineService.UpdateMachineStatusAsync(id, statusDto);

            if (machine is null)
            {
                return NotFound();
            }

            return Ok(machine);
        }
    }
}