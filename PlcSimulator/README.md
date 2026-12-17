# PLC Simulator

A .NET 9 Modbus TCP simulator for five machine units. It listens on `127.0.0.1:5020` and exposes three holding registers per unit: status at address 0, temperature in tenths of a degree Celsius at address 1, and a one-second heartbeat counter at address 2.

## Run

From the repository root:

```powershell
dotnet run --project PlcSimulator/PlcSimulator.csproj
```

The simulator uses Modbus unit IDs 1 through 5. Initial status is Stopped and initial temperature is 60.0 C. Temperature auto-drift is off at startup.

## Console commands

| Command | Action |
|---|---|
| `run <unit>` | Set status to Running (0). |
| `stop <unit>` | Set status to Stopped (1). |
| `maint <unit>` | Set status to Maintenance (2). |
| `fault <unit>` | Set status to Fault (3). |
| `hot <unit>` | Set temperature/base to 105.0 C. |
| `cool <unit>` | Set temperature/base to 60.0 C. |
| `auto on` / `auto off` | Enable or disable temperature drift for all units. |
| `show` | Display status, temperature, heartbeat, and auto mode for every unit. |
| `help` | Show the command list. |
| `quit` | Stop the server and exit. |

Press Ctrl+C to stop gracefully. When auto mode is on, temperature varies by up to 0.5 C around each unit's base and stays within 40.0 C to 130.0 C.
