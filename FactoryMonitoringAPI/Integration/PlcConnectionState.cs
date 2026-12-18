using System.Collections.ObjectModel;

namespace FactoryMonitoringAPI.Integration
{
    public sealed class PlcConnectionState
    {
        private readonly object _sync = new();
        private readonly Dictionary<int, PlcMachineSignalSnapshot> _lastSignals = new();
        private bool _connected;
        private DateTime? _lastSuccessfulPollUtc;
        private string? _lastError;

        public bool MarkConnected(int machineId, MachineSignal signal)
        {
            lock (_sync)
            {
                var changed = !_connected;
                _connected = true;
                _lastSuccessfulPollUtc = DateTime.UtcNow;
                _lastError = null;
                _lastSignals[machineId] = new PlcMachineSignalSnapshot(
                    machineId,
                    signal.Status,
                    signal.Temperature,
                    signal.Heartbeat,
                    _lastSuccessfulPollUtc.Value);
                return changed;
            }
        }

        public bool MarkDisconnected(string error)
        {
            lock (_sync)
            {
                var changed = _connected;
                _connected = false;
                _lastError = Sanitize(error);
                return changed;
            }
        }

        public PlcConnectionSnapshot GetSnapshot()
        {
            lock (_sync)
            {
                return new PlcConnectionSnapshot(
                    _connected,
                    _lastSuccessfulPollUtc,
                    _lastError,
                    new ReadOnlyDictionary<int, PlcMachineSignalSnapshot>(
                        new Dictionary<int, PlcMachineSignalSnapshot>(_lastSignals)));
            }
        }

        private static string Sanitize(string error)
        {
            var sanitized = new string((error ?? string.Empty)
                .Where(character => !char.IsControl(character))
                .Take(200)
                .ToArray());
            return string.IsNullOrWhiteSpace(sanitized) ? "PLC communication failed." : sanitized;
        }
    }

    public sealed record PlcMachineSignalSnapshot(
        int MachineId,
        Models.MachineStatus Status,
        decimal Temperature,
        ushort Heartbeat,
        DateTime RecordedAtUtc);

    public sealed record PlcConnectionSnapshot(
        bool Connected,
        DateTime? LastSuccessfulPollUtc,
        string? LastError,
        IReadOnlyDictionary<int, PlcMachineSignalSnapshot> LastSignals);
}
