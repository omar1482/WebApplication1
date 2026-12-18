using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.DTOs.Plc
{
    public class PlcStatusResponseDto
    {
        public bool Enabled { get; set; }

        public bool Connected { get; set; }

        public DateTime? LastSuccessfulPollUtc { get; set; }

        public string? LastError { get; set; }

        public int PollIntervalSeconds { get; set; }

        public IReadOnlyCollection<PlcMachineSignalDto> Machines { get; set; } = Array.Empty<PlcMachineSignalDto>();
    }

    public class PlcMachineSignalDto
    {
        public int MachineId { get; set; }

        public MachineStatus Status { get; set; }

        public decimal Temperature { get; set; }

        public ushort Heartbeat { get; set; }

        public DateTime RecordedAtUtc { get; set; }
    }
}
