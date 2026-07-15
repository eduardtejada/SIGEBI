using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Application.Interfaces;
using SIGEBI.Application.Services;
using SIGEBI.Persistence.Interfaces.Notifications;
using SIGEBI.Persistence.Repositories.Notifications;

namespace SIGEBI.IOC.Dependencies;

/// <summary>
/// Inyección de dependencias del módulo Notifications: repositorio y servicio de aplicación.
/// </summary>
public static class NotificationDependency
{
    public static IServiceCollection AddNotificationDependency(this IServiceCollection services)
    {
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<INotificationService, NotificationService>();
        return services;
    }
}
