using Microsoft.EntityFrameworkCore;
using SixBee.App.Models;

namespace SixBee.App.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasIndex(a => a.AppointmentDateTime);
        });

        modelBuilder.Entity<AdminUser>(entity =>
        {
            entity.HasIndex(a => a.Email).IsUnique();
        });
    }

    public override int SaveChanges()
    {
        SetTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void SetTimestamps()
    {
        var entries = ChangeTracker.Entries<Appointment>();
        var now = DateTime.UtcNow;

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
            {
                NormaliseDateTimeKinds(entry.Entity);
            }

            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
    }

    private static void NormaliseDateTimeKinds(Appointment entity)
    {
        // Npgsql requires DateTime.Kind == Utc for timestamptz columns.
        // The datetime-local HTML input produces Kind=Unspecified, so we
        // normalise here to prevent ArgumentException on save.
        if (entity.AppointmentDateTime.Kind != DateTimeKind.Utc)
            entity.AppointmentDateTime = DateTime.SpecifyKind(entity.AppointmentDateTime, DateTimeKind.Utc);
    }
}
