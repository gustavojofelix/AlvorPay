using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Application;
using AlvorPay.Modules.Merchants.Application.Applications;
using AlvorPay.Modules.Merchants.Application.Credentials;
using AlvorPay.Modules.Merchants.Application.Merchants;
using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AlvorPay.Modules.Merchants.Infrastructure;

public static class MerchantsModule
{
    /// <summary>Adds the module's data access, which is all the worker needs.</summary>
    public static IServiceCollection AddMerchantsPersistence(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddModuleDbContext<MerchantsDbContext>(MerchantsDbContext.SchemaName);
        services.TryAddScoped<IMerchantStore, MerchantStore>();
        services.TryAddScoped<IApplicationDirectory, ApplicationDirectory>();
        services.AddOptions();
        services.TryAddScoped<IPaymentRules, PaymentRulesQuery>();
        services.TryAddSingleton<IMerchantDirectory, ScopedMerchantDirectory>();
        services.TryAddSingleton<IMerchantNames, AuditedMerchantNames>();
        return services;
    }

    public static IServiceCollection AddMerchantsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        services.AddMerchantsPersistence();
        services.AddOptions<ApiCredentialOptions>()
            .Bind(configuration.GetSection(ApiCredentialOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddSingleton<IApplicationAuthenticator, ScopedApplicationAuthenticator>();
        services.AddScoped<RegisterMerchantHandler>();
        services.AddScoped<ChangeMerchantStatusHandler>();
        services.AddScoped<ChangePaymentMethodHandler>();
        services.AddScoped<MerchantAdministration>();
        services.AddScoped<ApplicationAdministration>();
        services.AddScoped<RegisterApplicationHandler>();
        services.AddScoped<IssueCredentialHandler>();
        services.AddScoped<RevokeCredentialHandler>();
        return services;
    }
}
