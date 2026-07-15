using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Application.Interfaces;
using SIGEBI.Application.Services;
using SIGEBI.Persistence.Interfaces.Penalties;
using SIGEBI.Persistence.Repositories.Penalties;

namespace SIGEBI.IOC.Dependencies;

/// <summary>
/// Inyección de dependencias del módulo Penalties: repositorio y servicio de aplicación.
/// </summary>
public static class PenaltyDependency
{
    public static IServiceCollection AddPenaltyDependency(this IServiceCollection services)
    {
        services.AddScoped<IPenaltyRepository, PenaltyRepository>();
        services.AddScoped<IPenaltyService, PenaltyService>();
        return services;
    }
}
