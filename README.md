# Factory Monitoring System API

The Factory Monitoring System API is a backend for simulating and managing industrial equipment, machine status history, and alarms. It is designed to provide a foundation for later integration with PLC, SCADA, OPC UA, or other industrial systems.

## Tech stack

- ASP.NET Core Web API (.NET 9)
- Entity Framework Core 9
- SQL Server
- C# and LINQ
- Swagger / Swashbuckle

## Architecture

The main application flow is **Controllers ? Service interfaces ? Services ? `ApplicationDbContext` ? SQL Server**. DTOs define API request and response shapes, and an `IExceptionHandler` provides centralized exception handling with sanitized ProblemDetails for handled conflicts and unexpected server errors. `DatabaseTestController` is a diagnostic exception that accesses the DbContext directly; `WeatherForecastController` is template sample code.

The project does not use the Repository Pattern or AutoMapper; the existing service and EF Core layers provide the needed separation without extra abstractions or mapping dependencies.

## Features implemented

- Machine creation, retrieval, update, deletion, and status updates (`Running`, `Stopped`, `Maintenance`, `Fault`).
- Machine search by name and description, filtering by status and location, sorting, and pagination.
- Automatic machine status history, including initial status records and status-change reasons.
- Alarm severity levels (`Info`, `Warning`, `Critical`), alarm acknowledgement, filtering, sorting, and pagination.
- Automatic Critical `MACHINE_FAULT` alarm when a machine changes to `Fault`; the optional status-change reason is included in the alarm description where it fits the 500-character limit.
- SQL Server `RowVersion` optimistic concurrency; detected concurrency conflicts return 409 Conflict.
- Restricted machine deletion; a machine with status history or alarms cannot be physically deleted and receives 409 Conflict.
- Automatic request validation returns structured 400 validation responses. Controllers return 404 for missing resources. The global exception handler returns sanitized ProblemDetails for handled 409 conflicts and unexpected 500 errors.
- Dashboard summary with total machines, machine counts by status, active alarm counts, and active alarms by severity.
- Machine reliability metrics based on status history, including uptime, downtime, availability, fault hours, failure count, MTTR, MTBF, and current fault state.

## API endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/Machines` | Search, filter, sort, and page machines. |
| GET | `/api/Machines/{id}` | Retrieve a machine by ID. |
| POST | `/api/Machines` | Create a machine and its initial status-history record. |
| PUT | `/api/Machines/{id}` | Update machine details. |
| DELETE | `/api/Machines/{id}` | Delete a machine if it has no restricted related records. |
| PATCH | `/api/Machines/{id}/status` | Update machine status and record history; entering `Fault` also creates a Critical alarm. |
| GET | `/api/Machines/{id}/status-history` | Retrieve paginated status history for a machine. |
| GET | `/api/Machines/{id}/alarms` | Retrieve paginated alarms for a machine. |
| GET | `/api/MachineStatusHistory` | Retrieve paginated status history across machines, with optional filters. |
| GET | `/api/Alarms` | Retrieve alarms with optional machine, severity, acknowledgement, and creation-date filters. |
| GET | `/api/Alarms/{id}` | Retrieve an alarm by ID. |
| PATCH | `/api/Alarms/{id}/acknowledge` | Acknowledge an alarm; acknowledging an already acknowledged alarm returns 409. |
| GET | `/api/Dashboard/summary` | Retrieve machine and active-alarm dashboard totals grouped by status and severity. |
| GET | `/api/Dashboard/machines/{id}/reliability` | Retrieve reliability metrics for a machine over a configurable date range. |
| GET | `/api/DatabaseTest/connection` | Diagnostic endpoint that checks database connectivity. |
| GET | `/WeatherForecast` | ASP.NET Core template sample endpoint; unrelated to factory monitoring. |

Machine list parameters include `Search`, `Status`, `Location`, `SortBy`, `SortDescending`, `PageNumber`, and `PageSize`. History and alarm endpoints also accept their respective query filters and pagination parameters.

The dashboard summary endpoint always includes all machine statuses (`Running`, `Stopped`, `Maintenance`, and `Fault`) and all alarm severities (`Info`, `Warning`, and `Critical`), including groups with zero records. The reliability endpoint accepts optional `From` and `To` UTC date-time values; it defaults to a 30-day observation window and supports windows up to 365 days. Reliability calculations use `MachineStatusHistory`, treat the initial baseline record as the starting state, and report completed fault periods for MTTR while excluding ongoing faults from the MTTR average.

## Database

- **Machine** stores machine details, current status, creation time, and SQL Server `RowVersion` concurrency token.
- **MachineStatusHistory** stores each initial status and subsequent status transition, including previous and new status, timestamp, and optional reason.
- **Alarm** stores an alarm code, description, severity, creation time, and acknowledgement state and timestamp.
- **Dashboard reliability** is calculated from `MachineStatusHistory`; it does not introduce an additional database entity or table.

A machine has one-to-many relationships with status history records and alarms. Both relationships use `DeleteBehavior.Restrict`, so related records prevent physical machine deletion. EF Core migrations are included in the project for the database model.

## Getting started

### Prerequisites

- .NET 9 SDK
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 (optional; useful for the Package Manager Console)

### Configure the database

Set `ConnectionStrings:DefaultConnection` in `FactoryMonitoringAPI/appsettings.json` to a connection string for your environment. Use placeholders only in shared examples and keep real credentials in an appropriate secret store.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<SERVER>;Database=<DATABASE>;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Apply migrations

From Visual Studio's Package Manager Console, with `FactoryMonitoringAPI` selected as the default project, run:

```powershell
Update-Database
```

Alternatively, from the repository root, run:

```bash
dotnet ef database update --project FactoryMonitoringAPI/FactoryMonitoringAPI.csproj
```

### Run the API

From the repository root:

```bash
dotnet run --project FactoryMonitoringAPI/FactoryMonitoringAPI.csproj
```

Use a Development launch profile and open the application's base URL followed by `/swagger`. Swagger is configured for the Development environment.

## Roadmap

The following items are planned and are not implemented features of the current API:

- Maintenance management.
- JWT authentication and roles.
- React frontend.
- PLC, OPC UA, and Modbus integration layer.
- SignalR real-time updates.
