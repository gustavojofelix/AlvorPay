using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Creation;
using AlvorPay.Modules.Payments.Application.Processing;
using AlvorPay.Modules.Payments.Application.Reviews;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Infrastructure.Processing;
using AlvorPay.Modules.Providers.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AlvorPay.Modules.Payments.Infrastructure;

public static class PaymentsModule
{
    // Twice the longest provider timeout, so no payment is checked while its submission is still running.
    private static readonly TimeSpan MinWorkLease = 2 * IPaymentProviders.MaxTimeout;

    /// <summary>Adds the module. The host must also add the Merchants and Providers modules.</summary>
    public static IServiceCollection AddPaymentsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        PaymentOptions options = new();
        configuration.GetSection(PaymentOptions.SectionName).Bind(options);
        if (options.WorkLease < MinWorkLease)
        {
            throw new InvalidOperationException(
                $"{PaymentOptions.SectionName}:{nameof(options.WorkLease)} must be at least {MinWorkLease}.");
        }

        services.AddSingleton(options);
        services.TryAddSingleton(TimeProvider.System);
        services.AddPaymentsAdministration();
        services.AddScoped<CreatePaymentHandler>();
        services.AddScoped<BeginPaymentWorkHandler>();
        services.AddScoped<RecordProviderResultHandler>();
        services.AddMetrics();
        services.AddSingleton<PaymentsTelemetry>();
        services.AddSingleton<PaymentProcessor>();
        return services;
    }

    /// <summary>Adds only what administrative commands need.</summary>
    public static IServiceCollection AddPaymentsAdministration(this IServiceCollection services) =>
        services.AddModuleDbContext<PaymentsDbContext>(PaymentsDbContext.SchemaName)
            .AddScoped<IPaymentStore, PaymentStore>()
            .AddScoped<CloseReviewHandler>();

    /// <summary>Submits and checks payments in the background. Needed only by the worker.</summary>
    public static IServiceCollection AddPaymentProcessing(this IServiceCollection services) =>
        services.AddHostedService<PaymentWorker>().AddHostedService<PaymentsMaintenance>();
}
