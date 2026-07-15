using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Application.Interfaces;
using SIGEBI.Application.Services;
using SIGEBI.Persistence.Interfaces.Reports;
using SIGEBI.Persistence.Repositories.Reports;

namespace SIGEBI.IOC.Dependencies;

/// <summary>
/// Inyección de dependencias del módulo Reports: repositorio y servicio de aplicación.
/// </summary>
public static class AuditLogDependency
{
    public static IServiceCollection AddAuditLogDependency(this IServiceCollection services)
    {
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        return services;
    }
}
