using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Billing.Application;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using AlvorPay.Modules.Billing.Infrastructure.Processing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AlvorPay.Modules.Billing.Infrastructure;

public static class BillingModule
{
    /// <summary>Adds the module. The host must also add the Merchants module.</summary>
    public static IServiceCollection AddBillingModule(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddModuleDbContext<BillingDbContext>(BillingDbContext.SchemaName);
        services.AddScoped<IBillingStore, BillingStore>();
        services.AddScoped<SubscriptionAdministration>();
        services.AddScoped<InvoiceAdministration>();
        services.AddScoped<BillingRunHandler>();
        services.AddSingleton<BillingProcessor>();
        return services;
    }

    /// <summary>Drafts invoices in the background. Needed only by the worker.</summary>
    public static IServiceCollection AddBillingProcessing(this IServiceCollection services) =>
        services.AddHostedService<BillingRun>();
}
