namespace FactoryMonitoringAPI.Integration
{
    public class PlcCommunicationException : Exception
    {
        public PlcCommunicationException(string message)
            : base(message)
        {
        }
    }
}
