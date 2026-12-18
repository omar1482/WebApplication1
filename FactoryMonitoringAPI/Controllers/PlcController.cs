using FactoryMonitoringAPI.DTOs.Plc;
using FactoryMonitoringAPI.Integration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FactoryMonitoringAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/Plc")]
    public class PlcController : ControllerBase
    {
        private readonly PlcConnectionState _connectionState;
        private readonly PlcOptions _options;

        public PlcController(PlcConnectionState connectionState, IOptions<PlcOptions> options)
        {
            _connectionState = connectionState;
            _options = options.Value;
        }

        [HttpGet("status")]
        public ActionResult<PlcStatusResponseDto> GetStatus()
        {
            var snapshot = _connectionState.GetSnapshot();
            return Ok(new PlcStatusResponseDto
            {
                Enabled = _options.Enabled,
                Connected = snapshot.Connected,
                LastSuccessfulPollUtc = snapshot.LastSuccessfulPollUtc,
                LastError = snapshot.LastError,
                PollIntervalSeconds = _options.PollIntervalSeconds,
                Machines = snapshot.LastSignals.Values
                    .OrderBy(signal => signal.MachineId)
                    .Select(signal => new PlcMachineSignalDto
                    {
                        MachineId = signal.MachineId,
                        Status = signal.Status,
                        Temperature = signal.Temperature,
                        Heartbeat = signal.Heartbeat,
                        RecordedAtUtc = signal.RecordedAtUtc
                    })
                    .ToArray()
            });
        }
    }
}
