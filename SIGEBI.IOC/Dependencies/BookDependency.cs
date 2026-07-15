using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Application.Interfaces;
using SIGEBI.Application.Services;
using SIGEBI.Persistence.Interfaces.Catalog;
using SIGEBI.Persistence.Repositories.Catalog;

namespace SIGEBI.IOC.Dependencies;

/// <summary>
/// Inyección de dependencias del módulo Catalog: repositorio y servicio de aplicación.
/// </summary>
public static class BookDependency
{
    public static IServiceCollection AddBookDependency(this IServiceCollection services)
    {
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IBookService, BookService>();
        return services;
    }
}
