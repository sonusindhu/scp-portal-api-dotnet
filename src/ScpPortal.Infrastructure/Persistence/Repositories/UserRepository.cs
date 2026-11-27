
using Microsoft.EntityFrameworkCore;
using ScpPortal.Application.Interfaces.Repositories;
using ScpPortal.Domain.Entities;
using ScpPortal.Infrastructure.Persistence;

namespace ScpPortal.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(
    ScpPortalDbContext dbContext) : IUserRepository
{
    public Task<User?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Users
            .FirstOrDefaultAsync(
                user => user.Id == id,
                cancellationToken);
    }

    public Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Users
            .FirstOrDefaultAsync(
                user => user.Email == email,
                cancellationToken);
    }

    public Task<User?> GetByPasswordResetTokenAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Users
            .FirstOrDefaultAsync(
                user => user.PasswordResetToken == token,
                cancellationToken);
    }

    public async Task AddAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Users.AddAsync(user, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
