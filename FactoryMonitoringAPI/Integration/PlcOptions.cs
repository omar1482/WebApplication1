namespace FactoryMonitoringAPI.Integration
{
    public class PlcOptions
    {
        public bool Enabled { get; set; }

        public string Host { get; set; } = "127.0.0.1";

        public int Port { get; set; } = 5020;

        public int PollIntervalSeconds { get; set; } = 3;

        public int TimeoutMilliseconds { get; set; } = 2000;

        public decimal HighTemperatureCelsius { get; set; } = 100;

        public int TelemetryIntervalSeconds { get; set; } = 10;

        public List<PlcMachineMapping> Machines { get; set; } = new();

        public bool IsValid(out string failureMessage)
        {
            if (string.IsNullOrWhiteSpace(Host))
            {
                failureMessage = "Plc:Host must be configured when PLC integration is enabled.";
                return false;
            }

            if (Port is < 1 or > 65535)
            {
                failureMessage = "Plc:Port must be between 1 and 65535.";
                return false;
            }

            if (PollIntervalSeconds < 1)
            {
                failureMessage = "Plc:PollIntervalSeconds must be greater than zero.";
                return false;
            }

            if (TimeoutMilliseconds < 1)
            {
                failureMessage = "Plc:TimeoutMilliseconds must be greater than zero.";
                return false;
            }

            if (TelemetryIntervalSeconds < 1)
            {
                failureMessage = "Plc:TelemetryIntervalSeconds must be greater than zero.";
                return false;
            }

            if (HighTemperatureCelsius is < -999.9m or > 9999.9m)
            {
                failureMessage = "Plc:HighTemperatureCelsius must fit the telemetry decimal(5,1) range.";
                return false;
            }

            if (Machines is null || Machines.Count == 0 ||
                Machines.Any(mapping => mapping is null || mapping.MachineId <= 0 || mapping.UnitId is < 0 or > 255))
            {
                failureMessage = "Plc:Machines must contain mappings with positive MachineId values and UnitId values from 0 to 255.";
                return false;
            }

            if (Machines.Select(mapping => mapping.MachineId).Distinct().Count() != Machines.Count)
            {
                failureMessage = "Plc:Machines cannot contain duplicate MachineId values.";
                return false;
            }

            failureMessage = string.Empty;
            return true;
        }
    }

    public class PlcMachineMapping
    {
        public int MachineId { get; set; }

        public int UnitId { get; set; }
    }
}
