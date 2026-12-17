// See https://aka.ms/new-console-template for more information
using System.Net;
using FluentModbus;
using Microsoft.Extensions.Logging.Abstractions;

const int machineCount = 5;
const int port = 5020;
const ushort minimumTemperature = 400;
const ushort maximumTemperature = 1300;

var server = new ModbusTcpServer(NullLogger<ModbusTcpServer>.Instance, isAsynchronous: false);
var machines = new List<SimulatedMachine>();

for (byte unitId = 1; unitId <= machineCount; unitId++)
{
    server.AddUnit(unitId);
    var registers = server.GetHoldingRegisters(unitId);
    lock (server.Lock)
    {
        registers[0] = 1;
        registers[1] = 600;
        registers[2] = 0;
    }

    machines.Add(new SimulatedMachine(unitId, 600));
}

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellation.Cancel();
};

try
{
    server.Start(new IPEndPoint(IPAddress.Loopback, port));
    Console.WriteLine($"PLC simulator listening on 127.0.0.1:{port} (units 1-5).");
    PrintHelp();

    var simulationTask = RunSimulationAsync(server, machines, cancellation.Token);
    try
    {
        while (!cancellation.IsCancellationRequested)
        {
            Console.Write("plc> ");
            var input = await Console.In.ReadLineAsync(cancellation.Token);
            if (input is null)
            {
                break;
            }

            if (!HandleCommand(input, server, machines, cancellation))
            {
                break;
            }
        }
    }
    catch (OperationCanceledException)
    {
    }
    finally
    {
        cancellation.Cancel();
        try
        {
            await simulationTask;
        }
        catch (OperationCanceledException)
        {
        }
    }
}
catch (Exception exception)
{
    Console.Error.WriteLine($"Could not start the Modbus server: {exception.Message}");
}
finally
{
    server.Stop();
    Console.WriteLine("PLC simulator stopped.");
}

static async Task RunSimulationAsync(
    ModbusTcpServer server,
    IReadOnlyList<SimulatedMachine> machines,
    CancellationToken cancellationToken)
{
    using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

    while (await timer.WaitForNextTickAsync(cancellationToken))
    {
        lock (server.Lock)
        {
            foreach (var machine in machines)
            {
                var registers = server.GetHoldingRegisters(machine.UnitId);
                registers[2] = unchecked((short)(unchecked((ushort)registers[2]) + 1));

                if (machine.AutoTemperature)
                {
                    var drift = Random.Shared.Next(-5, 6);
                    var temperature = Math.Clamp(machine.BaseTemperature + drift, minimumTemperature, maximumTemperature);
                    registers[1] = (short)temperature;
                }
            }
        }
    }
}

static bool HandleCommand(
    string input,
    ModbusTcpServer server,
    IReadOnlyList<SimulatedMachine> machines,
    CancellationTokenSource cancellation)
{
    var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    if (parts.Length == 0)
    {
        return true;
    }

    var command = parts[0].ToLowerInvariant();
    if (command == "quit")
    {
        cancellation.Cancel();
        return false;
    }

    if (command == "help")
    {
        PrintHelp();
        return true;
    }

    if (command == "show")
    {
        ShowMachines(server, machines);
        return true;
    }

    if (command == "auto")
    {
        if (parts.Length != 2 || (parts[1] != "on" && parts[1] != "off"))
        {
            Console.WriteLine("Usage: auto on|off");
            return true;
        }

        lock (server.Lock)
        {
            var enabled = parts[1] == "on";
            foreach (var machine in machines)
            {
                machine.AutoTemperature = enabled;
            }
        }

        Console.WriteLine($"Automatic temperature drift {(parts[1] == "on" ? "enabled" : "disabled")}.");
        return true;
    }

    if (parts.Length != 2 || !int.TryParse(parts[1], out var unitNumber))
    {
        Console.WriteLine($"Usage: {command} <unit> (unit must be 1-{machines.Count}). Type 'help' for commands.");
        return true;
    }

    if (unitNumber < 1 || unitNumber > machines.Count)
    {
        Console.WriteLine($"Invalid unit '{unitNumber}'. Choose a unit from 1 to {machines.Count}.");
        return true;
    }

    var target = machines[unitNumber - 1];
    lock (server.Lock)
    {
        var registers = server.GetHoldingRegisters(target.UnitId);
        switch (command)
        {
            case "run":
                registers[0] = 0;
                break;
            case "stop":
                registers[0] = 1;
                break;
            case "maint":
                registers[0] = 2;
                break;
            case "fault":
                registers[0] = 3;
                break;
            case "hot":
                target.BaseTemperature = 1050;
                registers[1] = 1050;
                break;
            case "cool":
                target.BaseTemperature = 600;
                registers[1] = 600;
                break;
            default:
                Console.WriteLine($"Unknown command '{command}'. Type 'help' for commands.");
                return true;
        }
    }

    Console.WriteLine($"Updated unit {unitNumber}.");
    return true;
}

static void ShowMachines(ModbusTcpServer server, IReadOnlyList<SimulatedMachine> machines)
{
    lock (server.Lock)
    {
        Console.WriteLine("Unit  Status       Temperature  Heartbeat  Auto");
        Console.WriteLine("----  -----------  -----------  ---------  ----");
        foreach (var machine in machines)
        {
            var registers = server.GetHoldingRegisters(machine.UnitId);
            var status = registers[0] switch
            {
                0 => "Running",
                1 => "Stopped",
                2 => "Maintenance",
                3 => "Fault",
                _ => $"Unknown({registers[0]})"
            };

            Console.WriteLine(
                $"{machine.UnitId,4}  {status,-11}  {registers[1] / 10.0,8:F1} C  {unchecked((ushort)registers[2]),9}  {(machine.AutoTemperature ? "On" : "Off")}");
        }
    }
}

static void PrintHelp()
{
    Console.WriteLine("Commands: run|stop|maint|fault <unit>, hot|cool <unit>, auto on|off, show, help, quit");
}

sealed class SimulatedMachine(byte unitId, int baseTemperature)
{
    public byte UnitId { get; } = unitId;

    public int BaseTemperature { get; set; } = baseTemperature;

    public bool AutoTemperature { get; set; }
}
