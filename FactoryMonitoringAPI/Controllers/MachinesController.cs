using FactoryMonitoringAPI.Data;
using Microsoft.AspNetCore.Mvc;
using FactoryMonitoringAPI.DTOs.Alarms;
using FactoryMonitoringAPI.DTOs.Machines;
using FactoryMonitoringAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace FactoryMonitoringAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class MachinesController : ControllerBase
    {
        private readonly IMachineService _machineService;
        private readonly IAlarmService _alarmService;

        public MachinesController(IMachineService machineService, IAlarmService alarmService)
        {
            _machineService = machineService;
            _alarmService = alarmService;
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