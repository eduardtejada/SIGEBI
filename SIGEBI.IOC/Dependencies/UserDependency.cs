using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Application.Interfaces;
using SIGEBI.Application.Services;
using SIGEBI.Persistence.Interfaces.Users;
using SIGEBI.Persistence.Repositories.Users;

namespace SIGEBI.IOC.Dependencies;

/// <summary>
/// Inyección de dependencias del módulo Users: repositorio y servicio de aplicación.
/// </summary>
public static class UserDependency
{
    public static IServiceCollection AddUserDependency(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}
