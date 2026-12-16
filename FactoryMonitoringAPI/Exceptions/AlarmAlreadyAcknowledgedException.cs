namespace FactoryMonitoringAPI.Exceptions
{
    public sealed class AlarmAlreadyAcknowledgedException : Exception
    {
        public AlarmAlreadyAcknowledgedException()
            : base("This alarm has already been acknowledged.")
        {
        }
    }
}
