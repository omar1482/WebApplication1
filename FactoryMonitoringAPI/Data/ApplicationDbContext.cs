using Microsoft.EntityFrameworkCore;
using FactoryMonitoringAPI.Models;

namespace FactoryMonitoringAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Machine> Machines { get; set; }

        public DbSet<MachineStatusHistory> MachineStatusHistories { get; set; }

        public DbSet<MachineTelemetry> MachineTelemetry { get; set; }

        public DbSet<Alarm> Alarms { get; set; }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Machine>()
                .Property(machine => machine.RowVersion)
                .IsRowVersion();

            modelBuilder.Entity<MachineStatusHistory>(entity =>
            {
                entity.HasOne(history => history.Machine)
                    .WithMany(machine => machine.StatusHistory)
                    .HasForeignKey(history => history.MachineId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(history => new { history.MachineId, history.ChangedAt });
                entity.HasIndex(history => history.NewStatus);
            });

            modelBuilder.Entity<MachineTelemetry>(entity =>
            {
                entity.Property(telemetry => telemetry.Temperature)
                    .HasPrecision(5, 1);

                entity.Property(telemetry => telemetry.Status)
                    .HasConversion<int>();

                entity.HasOne(telemetry => telemetry.Machine)
                    .WithMany()
                    .HasForeignKey(telemetry => telemetry.MachineId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(telemetry => new { telemetry.MachineId, telemetry.RecordedAt });
            });

            modelBuilder.Entity<Alarm>(entity =>
            {
                entity.Property(alarm => alarm.AlarmCode)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(alarm => alarm.Description)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.HasOne(alarm => alarm.Machine)
                    .WithMany(machine => machine.Alarms)
                    .HasForeignKey(alarm => alarm.MachineId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(alarm => new { alarm.MachineId, alarm.CreatedAt });
                entity.HasIndex(alarm => alarm.Severity);
                entity.HasIndex(alarm => alarm.IsAcknowledged);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(user => user.Username)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(user => user.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.HasIndex(user => user.Username)
                    .IsUnique();
            });
        }
    }
}