using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.Integration
{
    public record MachineSignal(MachineStatus Status, decimal Temperature, ushort Heartbeat);
}
