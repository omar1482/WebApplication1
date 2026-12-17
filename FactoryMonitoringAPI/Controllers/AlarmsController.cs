using FactoryMonitoringAPI.DTOs.Alarms;
using FactoryMonitoringAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FactoryMonitoringAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class AlarmsController : ControllerBase
    {
        private readonly IAlarmService _alarmService;

        public AlarmsController(IAlarmService alarmService)
        {
            _alarmService = alarmService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAlarms([FromQuery] AlarmQueryParameters queryParameters)
        {
            var alarms = await _alarmService.GetAlarmsAsync(queryParameters);

            return Ok(alarms);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAlarmById(int id)
        {
            var alarm = await _alarmService.GetAlarmByIdAsync(id);

            if (alarm is null)
            {
                return NotFound();
            }

            return Ok(alarm);
        }

        [HttpPatch("{id:int}/acknowledge")]
        [Authorize(Policy = "CanOperate")]
        public async Task<IActionResult> AcknowledgeAlarm(int id)
        {
            var alarm = await _alarmService.AcknowledgeAlarmAsync(id);

            if (alarm is null)
            {
                return NotFound();
            }

            return Ok(alarm);
        }
    }
}
