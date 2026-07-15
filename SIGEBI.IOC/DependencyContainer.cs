using Microsoft.Extensions.DependencyInjection;
using SIGEBI.IOC.Dependencies;

namespace SIGEBI.IOC;

/// <summary>
/// Punto único de registro de todas las dependencias del sistema SIGEBI
/// (repositorios de Persistence + servicios de Application para cada módulo).
/// Debe invocarse desde el arranque de la aplicación (Program.cs de la API/Web),
/// mediante: builder.Services.AddSIGEBIDependencies();
/// </summary>
public static class DependencyContainer
{
    public static IServiceCollection AddSIGEBIDependencies(this IServiceCollection services)
    {
        services.AddUserDependency();
        services.AddBookDependency();
        services.AddLoanDependency();
        services.AddReturnDependency();
        services.AddPenaltyDependency();
        services.AddNotificationDependency();
        services.AddAuditLogDependency();

        return services;
    }
}
