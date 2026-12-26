using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Providers.Application;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Providers.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AlvorPay.Modules.Providers.Infrastructure;

public static class ProvidersPersistence
{
    /// <summary>Adds only the module's data access.</summary>
    public static IServiceCollection AddProvidersPersistence(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddModuleDbContext<ProvidersDbContext>(ProvidersDbContext.SchemaName);
        services.AddScoped<IProviderAvailability, ProviderAvailability>();
        services.AddSingleton<IProviderMonitor, ScopedProviderMonitor>();
        return services;
    }
}
