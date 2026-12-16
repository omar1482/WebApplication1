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
        }
    }
}