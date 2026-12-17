namespace FactoryMonitoringAPI.Exceptions
{
    public sealed class UserManagementConflictException : Exception
    {
        public UserManagementConflictException(string message)
            : base(message)
        {
        }
    }
}
