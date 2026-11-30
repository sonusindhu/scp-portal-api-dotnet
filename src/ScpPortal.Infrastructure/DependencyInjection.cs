
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ScpPortal.Infrastructure.Persistence;
using ScpPortal.Application.Interfaces.Repositories;
using ScpPortal.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Identity;
using ScpPortal.Application.Interfaces.Security;
using ScpPortal.Domain.Entities;
using ScpPortal.Infrastructure.Security;

namespace ScpPortal.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ScpPortalDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IUserPasswordHasher, IdentityPasswordHasher>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
