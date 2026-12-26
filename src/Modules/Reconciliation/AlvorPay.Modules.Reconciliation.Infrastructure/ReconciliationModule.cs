using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Application;
using AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Infrastructure.Processing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AlvorPay.Modules.Reconciliation.Infrastructure;

public static class ReconciliationModule
{
    /// <summary>Adds the module. The host must also add the Payments and Providers modules.</summary>
    public static IServiceCollection AddReconciliationModule(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddModuleDbContext<ReconciliationDbContext>(ReconciliationDbContext.SchemaName);
        services.AddScoped<IReconciliationStore, ReconciliationStore>();
        services.AddScoped<ReconciliationAdministration>();
        services.AddScoped<BatchHandler>();
        services.AddSingleton<ReconciliationProcessor>();
        return services;
    }

    /// <summary>Compares statements in the background, every day and on request. Needed only by the worker.</summary>
    public static IServiceCollection AddReconciliationProcessing(this IServiceCollection services) => services
        .AddHostedService<ReconciliationWorker>()
        .AddHostedService<DailyReconciliation>();
}
