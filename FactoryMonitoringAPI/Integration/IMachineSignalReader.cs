namespace FactoryMonitoringAPI.Integration
{
    public interface IMachineSignalReader
    {
        Task<MachineSignal> ReadAsync(int unitId, CancellationToken cancellationToken);
    }
}
