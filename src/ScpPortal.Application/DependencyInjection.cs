
using Microsoft.Extensions.DependencyInjection;
using ScpPortal.Application.Services;

namespace ScpPortal.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<AuthService>();

        return services;
    }
}
