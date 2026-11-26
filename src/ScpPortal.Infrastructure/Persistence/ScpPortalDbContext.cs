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
}