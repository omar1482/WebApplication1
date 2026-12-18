using FactoryMonitoringAPI.Data;
using FactoryMonitoringAPI.DTOs.Machines;
using FactoryMonitoringAPI.Exceptions;
using FactoryMonitoringAPI.Models;
using FactoryMonitoringAPI.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FactoryMonitoringAPI.Services.Implementations
{
    public class MachineService : IMachineService
    {
        private const string MachineStatusHistoryForeignKeyName =
            "FK_MachineStatusHistories_Machines_MachineId";
        private const string AlarmForeignKeyName = "FK_Alarms_Machines_MachineId";
        private const string MachineTelemetryForeignKeyName = "FK_MachineTelemetry_Machines_MachineId";

        private readonly ApplicationDbContext _context;

        public MachineService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedMachinesResponseDto> GetAllMachinesAsync(MachineQueryParameters parameters)
        {
            var query = _context.Machines.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                var search = parameters.Search.Trim();
                query = query.Where(machine =>
                    machine.Name.Contains(search) ||
                    (machine.Description != null && machine.Description.Contains(search)));
            }

            if (parameters.Status.HasValue)
            {
                query = query.Where(machine => machine.Status == parameters.Status.Value);
            }

            if (!string.IsNullOrWhiteSpace(parameters.Location))
            {
                var location = parameters.Location.Trim();
                query = query.Where(machine => machine.Location.Contains(location));
            }

            var totalCount = await query.CountAsync();
            query = ApplySorting(query, parameters.SortBy, parameters.SortDescending);

            var skip = (int)Math.Min(((long)parameters.PageNumber - 1) * parameters.PageSize, int.MaxValue);
            var machines = await query
                .Skip(skip)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedMachinesResponseDto
            {
                Items = machines.Select(MapToResponse).ToList(),
                TotalCount = totalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)parameters.PageSize)
            };
        }

        public async Task<MachineResponseDto?> GetMachineByIdAsync(int id)
        {
            var machine = await _context.Machines
                .AsNoTracking()
                .FirstOrDefaultAsync(machine => machine.Id == id);

            return machine is null ? null : MapToResponse(machine);
        }

        public async Task<MachineResponseDto> CreateMachineAsync(CreateMachineDto machineDto)
        {
            var machine = new Machine
            {
                Name = machineDto.Name,
                Description = machineDto.Description,
                Location = machineDto.Location
            };

            machine.StatusHistory.Add(new MachineStatusHistory
            {
                PreviousStatus = null,
                NewStatus = machine.Status,
                ChangedAt = DateTime.UtcNow,
                Reason = null
            });

            _context.Machines.Add(machine);
            await _context.SaveChangesAsync();

            return MapToResponse(machine);
        }

        public async Task<MachineResponseDto?> UpdateMachineAsync(int id, UpdateMachineDto machineDto)
        {
            var machine = await _context.Machines.FindAsync(id);
            if (machine is null)
            {
                return null;
            }

            machine.Name = machineDto.Name;
            machine.Description = machineDto.Description;
            machine.Location = machineDto.Location;

            await _context.SaveChangesAsync();

            return MapToResponse(machine);
        }

        public async Task<bool> DeleteMachineAsync(int id)
        {
            var machine = await _context.Machines.FindAsync(id);
            if (machine is null)
            {
                return false;
            }

            _context.Machines.Remove(machine);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException exception) when (IsForeignKeyRestriction(exception))
            {
                throw new MachineHasStatusHistoryException(exception);
            }

            return true;
        }

        public async Task<MachineResponseDto?> UpdateMachineStatusAsync(int id, UpdateMachineStatusDto statusDto)
        {
            if (!Enum.IsDefined(statusDto.Status))
            {
                throw new ArgumentOutOfRangeException(nameof(statusDto.Status), "The machine status is not valid.");
            }

            var machine = await _context.Machines.FindAsync(id);
            if (machine is null)
            {
                return null;
            }

            var previousStatus = machine.Status;
            if (previousStatus == statusDto.Status)
            {
                return MapToResponse(machine);
            }

            machine.Status = statusDto.Status;
            _context.MachineStatusHistories.Add(new MachineStatusHistory
            {
                MachineId = machine.Id,
                PreviousStatus = previousStatus,
                NewStatus = statusDto.Status,
                ChangedAt = DateTime.UtcNow,
                Reason = statusDto.Reason
            });

            if (statusDto.Status == MachineStatus.Fault)
            {
                var description = string.IsNullOrWhiteSpace(statusDto.Reason)
                    ? "Machine entered Fault status."
                    : $"Machine entered Fault status. Reason: {statusDto.Reason}";

                if (description.Length > 500)
                {
                    description = description[..500];
                }

                _context.Alarms.Add(new Alarm
                {
                    AlarmCode = "MACHINE_FAULT",
                    MachineId = machine.Id,
                    Description = description,
                    Severity = AlarmSeverity.Critical,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            return MapToResponse(machine);
        }

        public async Task<PagedMachineStatusHistoryResponseDto?> GetMachineStatusHistoryAsync(
            int machineId,
            MachineStatusHistoryQueryParameters parameters)
        {
            var machineExists = await _context.Machines
                .AsNoTracking()
                .AnyAsync(machine => machine.Id == machineId);

            if (!machineExists)
            {
                return null;
            }

            var query = _context.MachineStatusHistories
                .AsNoTracking()
                .Where(history => history.MachineId == machineId);

            return await CreateHistoryPageAsync(query, parameters);
        }

        public async Task<PagedMachineStatusHistoryResponseDto> GetAllMachineStatusHistoryAsync(
            MachineStatusHistoryQueryParameters parameters)
        {
            var query = _context.MachineStatusHistories.AsNoTracking();

            if (parameters.MachineId.HasValue)
            {
                query = query.Where(history => history.MachineId == parameters.MachineId.Value);
            }

            if (parameters.Status.HasValue)
            {
                query = query.Where(history => history.NewStatus == parameters.Status.Value);
            }

            return await CreateHistoryPageAsync(query, parameters);
        }

        private static async Task<PagedMachineStatusHistoryResponseDto> CreateHistoryPageAsync(
            IQueryable<MachineStatusHistory> query,
            MachineStatusHistoryQueryParameters parameters)
        {
            var totalCount = await query.CountAsync();
            query = ApplyHistorySorting(query, parameters.SortBy, parameters.SortDescending);

            var skip = (int)Math.Min(((long)parameters.PageNumber - 1) * parameters.PageSize, int.MaxValue);
            var historyRecords = await query
                .Skip(skip)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedMachineStatusHistoryResponseDto
            {
                Items = historyRecords.Select(MapToHistoryResponse).ToList(),
                TotalCount = totalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)parameters.PageSize)
            };
        }

        private static IQueryable<MachineStatusHistory> ApplyHistorySorting(
            IQueryable<MachineStatusHistory> query,
            string? sortBy,
            bool sortDescending)
        {
            if (string.Equals(sortBy?.Trim(), "ChangedAt", StringComparison.OrdinalIgnoreCase))
            {
                return sortDescending
                    ? query.OrderByDescending(history => history.ChangedAt).ThenBy(history => history.Id)
                    : query.OrderBy(history => history.ChangedAt).ThenBy(history => history.Id);
            }

            return query.OrderByDescending(history => history.ChangedAt).ThenBy(history => history.Id);
        }

        private static MachineStatusHistoryResponseDto MapToHistoryResponse(MachineStatusHistory history)
        {
            return new MachineStatusHistoryResponseDto
            {
                Id = history.Id,
                MachineId = history.MachineId,
                PreviousStatus = history.PreviousStatus,
                NewStatus = history.NewStatus,
                ChangedAt = history.ChangedAt,
                Reason = history.Reason
            };
        }

        private static bool IsForeignKeyRestriction(DbUpdateException exception)
        {
            for (Exception? current = exception; current is not null; current = current.InnerException)
            {
                if (current is SqlException sqlException)
                {
                    foreach (SqlError error in sqlException.Errors)
                    {
                        if (error.Number == 547 &&
                            (error.Message.Contains(MachineStatusHistoryForeignKeyName, StringComparison.OrdinalIgnoreCase) ||
                             error.Message.Contains(AlarmForeignKeyName, StringComparison.OrdinalIgnoreCase) ||
                             error.Message.Contains(MachineTelemetryForeignKeyName, StringComparison.OrdinalIgnoreCase)))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static MachineResponseDto MapToResponse(Machine machine)
        {
            return new MachineResponseDto
            {
                Id = machine.Id,
                Name = machine.Name,
                Description = machine.Description,
                Location = machine.Location,
                Status = machine.Status,
                CreatedAt = machine.CreatedAt
            };
        }

        private static IQueryable<Machine> ApplySorting(
            IQueryable<Machine> query,
            string? sortBy,
            bool sortDescending)
        {
            return (sortBy?.Trim().ToLowerInvariant(), sortDescending) switch
            {
                ("name", true) => query.OrderByDescending(machine => machine.Name).ThenBy(machine => machine.Id),
                ("name", false) => query.OrderBy(machine => machine.Name).ThenBy(machine => machine.Id),
                ("createdat", false) => query.OrderBy(machine => machine.CreatedAt).ThenBy(machine => machine.Id),
                _ => query.OrderByDescending(machine => machine.CreatedAt).ThenBy(machine => machine.Id)
            };
        }
    }
}
