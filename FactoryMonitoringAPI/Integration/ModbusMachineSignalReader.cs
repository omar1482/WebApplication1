using FluentModbus;
using Microsoft.Extensions.Options;
using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.Integration
{
    public sealed class ModbusMachineSignalReader : IMachineSignalReader, IDisposable
    {
        private readonly PlcOptions _options;
        private readonly ILogger<ModbusMachineSignalReader> _logger;
        private readonly SemaphoreSlim _gate = new(1, 1);
        private ModbusTcpClient? _client;
        private string? _lastLoggedErrorText;

        public ModbusMachineSignalReader(
            IOptions<PlcOptions> options,
            ILogger<ModbusMachineSignalReader> logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        public async Task<MachineSignal> ReadAsync(int unitId, CancellationToken cancellationToken)
        {
            if (unitId is < 0 or > 255)
            {
                throw new PlcCommunicationException("PLC unit identifier is invalid.");
            }

            await _gate.WaitAsync(cancellationToken);
            try
            {
                try
                {
                    EnsureConnected();
                    using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                    timeout.CancelAfter(_options.TimeoutMilliseconds);
                    var unitIdentifier = (byte)unitId;
                    var registers = await _client!.ReadHoldingRegistersAsync<ushort>(
                        unitIdentifier,
                        0,
                        3,
                        timeout.Token);

                    var statusValue = registers.Span[0];
                    if (statusValue > 3)
                    {
                        throw new PlcCommunicationException("PLC returned an unsupported status value.");
                    }

                    var signal = new MachineSignal(
                        (MachineStatus)statusValue,
                        registers.Span[1] / 10m,
                        registers.Span[2]);
                    _lastLoggedErrorText = null;
                    return signal;
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (PlcCommunicationException exception)
                {
                    Disconnect();
                    LogReadError(exception);
                    throw;
                }
                catch (Exception exception)
                {
                    Disconnect();
                    LogReadError(exception);
                    throw new PlcCommunicationException("PLC communication failed.");
                }
            }
            finally
            {
                _gate.Release();
            }
        }

        private void LogReadError(Exception exception)
        {
            var error = exception.InnerException ?? exception;
            var errorText = $"{error.GetType().FullName}: {error.Message}";
            if (string.Equals(errorText, _lastLoggedErrorText, StringComparison.Ordinal))
            {
                return;
            }

            _lastLoggedErrorText = errorText;
            _logger.LogWarning(
                "PLC Modbus read failed: {ExceptionType}: {ExceptionMessage}",
                error.GetType().FullName,
                error.Message);
        }

        private void EnsureConnected()
        {
            if (_client?.IsConnected == true)
            {
                return;
            }

            Disconnect();
            var client = new ModbusTcpClient
            {
                ConnectTimeout = _options.TimeoutMilliseconds,
                ReadTimeout = _options.TimeoutMilliseconds,
                WriteTimeout = _options.TimeoutMilliseconds
            };

            try
            {
                var host = _options.Host.Contains(':') && !(_options.Host.StartsWith('[') && _options.Host.EndsWith(']'))
                    ? $"[{_options.Host}]"
                    : _options.Host;
                client.Connect($"{host}:{_options.Port}");
                _client = client;
            }
            catch
            {
                client.Disconnect();
                throw;
            }
        }

        private void Disconnect()
        {
            if (_client is null)
            {
                return;
            }

            try
            {
                _client.Disconnect();
            }
            catch
            {
            }
            finally
            {
                _client = null;
            }
        }

        public void Dispose()
        {
            Disconnect();
            _gate.Dispose();
        }
    }
}
