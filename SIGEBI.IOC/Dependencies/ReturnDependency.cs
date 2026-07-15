using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Application.Interfaces;
using SIGEBI.Application.Services;
using SIGEBI.Persistence.Interfaces.Returns;
using SIGEBI.Persistence.Repositories.Returns;

namespace SIGEBI.IOC.Dependencies;

/// <summary>
/// Inyección de dependencias del módulo Returns: repositorio y servicio de aplicación.
/// </summary>
public static class ReturnDependency
{
    public static IServiceCollection AddReturnDependency(this IServiceCollection services)
    {
        services.AddScoped<IReturnRepository, ReturnRepository>();
        services.AddScoped<IReturnService, ReturnService>();
        return services;
    }
}
