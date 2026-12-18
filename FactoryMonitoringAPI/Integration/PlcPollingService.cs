using System.Globalization;
using FactoryMonitoringAPI.Data;
using FactoryMonitoringAPI.DTOs.Machines;
using FactoryMonitoringAPI.Models;
using FactoryMonitoringAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FactoryMonitoringAPI.Integration
{
    public sealed class PlcPollingService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IMachineSignalReader _signalReader;
        private readonly PlcConnectionState _connectionState;
        private readonly PlcOptions _options;
        private readonly ILogger<PlcPollingService> _logger;
        private readonly Dictionary<int, DateTime> _lastTelemetryUtc = new();

        public PlcPollingService(
            IServiceScopeFactory scopeFactory,
            IMachineSignalReader signalReader,
            PlcConnectionState connectionState,
            IOptions<PlcOptions> options,
            ILogger<PlcPollingService> logger)
        {
            _scopeFactory = scopeFactory;
            _signalReader = signalReader;
            _connectionState = connectionState;
            _options = options.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(_options.PollIntervalSeconds));
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    await PollCycleAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch
                {
                }
            }
        }

        private async Task PollCycleAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var machineService = scope.ServiceProvider.GetRequiredService<IMachineService>();

            foreach (var mapping in _options.Machines)
            {
                cancellationToken.ThrowIfCancellationRequested();
                MachineSignal signal;
                try
                {
                    signal = await _signalReader.ReadAsync(mapping.UnitId, cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch
                {
                    if (_connectionState.MarkDisconnected("PLC communication failed."))
                    {
                        _logger.LogWarning("PLC connection state changed: disconnected.");
                    }

                    continue;
                }

                if (_connectionState.MarkConnected(mapping.MachineId, signal))
                {
                    _logger.LogInformation("PLC connection state changed: connected.");
                }

                try
                {
                    var machine = await machineService.GetMachineByIdAsync(mapping.MachineId);
                    if (machine is null)
                    {
                        continue;
                    }

                    if (machine.Status != signal.Status)
                    {
                        await machineService.UpdateMachineStatusAsync(
                            mapping.MachineId,
                            new UpdateMachineStatusDto
                            {
                                Status = signal.Status,
                                Reason = "PLC signal"
                            });
                    }

                    var hasPendingChanges = false;
                    if (signal.Temperature >= _options.HighTemperatureCelsius)
                    {
                        var hasUnacknowledgedHighTemperatureAlarm = await context.Alarms
                            .AsNoTracking()
                            .AnyAsync(alarm =>
                                alarm.MachineId == mapping.MachineId &&
                                alarm.AlarmCode == "HIGH_TEMP" &&
                                !alarm.IsAcknowledged,
                                cancellationToken);

                        if (!hasUnacknowledgedHighTemperatureAlarm)
                        {
                            context.Alarms.Add(new Alarm
                            {
                                AlarmCode = "HIGH_TEMP",
                                MachineId = mapping.MachineId,
                                Description = $"Temperature reached {signal.Temperature.ToString("F1", CultureInfo.InvariantCulture)} C.",
                                Severity = AlarmSeverity.Warning,
                                CreatedAt = DateTime.UtcNow
                            });
                            hasPendingChanges = true;
                        }
                    }

                    DateTime? telemetryRecordedAtUtc = null;
                    var nowUtc = DateTime.UtcNow;
                    if (!_lastTelemetryUtc.TryGetValue(mapping.MachineId, out var lastRecordedAtUtc) ||
                        nowUtc - lastRecordedAtUtc >= TimeSpan.FromSeconds(_options.TelemetryIntervalSeconds))
                    {
                        telemetryRecordedAtUtc = nowUtc;
                        context.MachineTelemetry.Add(new MachineTelemetry
                        {
                            MachineId = mapping.MachineId,
                            Temperature = signal.Temperature,
                            Status = signal.Status,
                            RecordedAt = nowUtc
                        });
                        hasPendingChanges = true;
                    }

                    if (hasPendingChanges)
                    {
                        await context.SaveChangesAsync(cancellationToken);
                        if (telemetryRecordedAtUtc.HasValue)
                        {
                            _lastTelemetryUtc[mapping.MachineId] = telemetryRecordedAtUtc.Value;
                        }
                    }
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch
                {
                    context.ChangeTracker.Clear();
                }
            }
        }
    }
}
