using Microsoft.Extensions.DependencyInjection;
using SIGEBI.Application.Interfaces;
using SIGEBI.Application.Services;
using SIGEBI.Persistence.Interfaces.Loans;
using SIGEBI.Persistence.Repositories.Loans;

namespace SIGEBI.IOC.Dependencies;

/// <summary>
/// Inyección de dependencias del módulo Loans: repositorio y servicio de aplicación.
/// </summary>
public static class LoanDependency
{
    public static IServiceCollection AddLoanDependency(this IServiceCollection services)
    {
        services.AddScoped<ILoanRepository, LoanRepository>();
        services.AddScoped<ILoanService, LoanService>();
        return services;
    }
}
