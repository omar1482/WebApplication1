namespace FactoryMonitoringAPI.Exceptions
{
    public sealed class MachineHasStatusHistoryException : Exception
    {
        public MachineHasStatusHistoryException(Exception innerException)
            : base("The machine cannot be deleted because it has related status history or alarms.", innerException)
        {
        }
    }
}
