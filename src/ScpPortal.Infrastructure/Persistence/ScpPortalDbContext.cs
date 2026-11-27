
using Microsoft.EntityFrameworkCore;
using ScpPortal.Domain.Entities;

namespace ScpPortal.Infrastructure.Persistence;

public sealed class ScpPortalDbContext(
    DbContextOptions<ScpPortalDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ScpPortalDbContext).Assembly);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        UpdateTimestamps();

        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();

        return base.SaveChangesAsync(
            acceptAllChangesOnSuccess,
            cancellationToken);
    }

    private void UpdateTimestamps()
    {
        var modifiedUsers = ChangeTracker
            .Entries<User>()
            .Where(entry => entry.State == EntityState.Modified);

        foreach (var entry in modifiedUsers)
        {
            entry.Property(user => user.UpdatedAt).CurrentValue =
                DateTime.UtcNow;

            entry.Property(user => user.UpdatedAt).IsModified = true;
        }
    }
}
