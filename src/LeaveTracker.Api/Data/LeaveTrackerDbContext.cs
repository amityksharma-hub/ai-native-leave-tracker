using LeaveTracker.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace LeaveTracker.Api.Data;

public class LeaveTrackerDbContext(DbContextOptions<LeaveTrackerDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        // SQLite drops DateTimeKind; timestamps are always stored and read as UTC.
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(employee =>
        {
            employee.Property(e => e.Name).IsRequired().HasMaxLength(100);
            employee.Property(e => e.AnnualAllowance).HasDefaultValue(18);
            employee.HasOne(e => e.Manager)
                .WithMany(m => m.DirectReports)
                .HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LeaveRequest>(request =>
        {
            request.Property(r => r.Type).HasConversion<string>();
            request.Property(r => r.Status).HasConversion<string>().IsConcurrencyToken();
            request.Property(r => r.Reason).HasMaxLength(200);
            request.Property(r => r.ManagerComment).HasMaxLength(200);
            request.HasIndex(r => new { r.EmployeeId, r.Status });
        });
    }

    private sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
        value => value,
        value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
