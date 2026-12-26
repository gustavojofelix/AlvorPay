using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Callbacks;
using AlvorPay.Modules.Payments.Application.Cancellation;
using AlvorPay.Modules.Payments.Application.Checkout;
using AlvorPay.Modules.Payments.Application.Creation;
using AlvorPay.Modules.Payments.Application.Processing;
using AlvorPay.Modules.Payments.Application.Refunds;
using AlvorPay.Modules.Payments.Application.Reviews;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Payments.Infrastructure.Endpoints.Checkout;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Infrastructure.Processing;
using AlvorPay.Modules.Payments.Infrastructure.Reports;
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

        // Test payments can be started from the portal, but never where live keys are accepted.
        options.AllowsTestPayments = string.Equals(
            configuration["ApiCredentials:Environment"], "Sandbox", StringComparison.OrdinalIgnoreCase);
        services.AddSingleton(options);
        services.TryAddSingleton(TimeProvider.System);
        services.AddPaymentsAdministration();
        services.AddScoped<IMoneyRecords, MoneyRecords>();
        services.AddScoped<PaymentFactory>();
        services.AddScoped<CreatePaymentHandler>();
        services.AddScoped<CancelPaymentHandler>();
        services.AddScoped<ApplyCallbackHandler>();
        services.AddScoped<CreateRefundHandler>();
        services.AddScoped<RefundWorkHandler>();
        services.AddScoped<CheckoutHandler>();
        services.AddSingleton<PublicCheckout>();
        services.AddSingleton<ProviderCallbackReceiver>();
        services.AddScoped<BeginPaymentWorkHandler>();
        services.AddScoped<RecordProviderResultHandler>();
        services.AddMetrics();
        services.AddSingleton<PaymentsTelemetry>();
        services.AddSingleton<PaymentProcessor>();
        services.AddSingleton<RefundProcessor>();
        return services;
    }

    /// <summary>Adds only what administrative commands need.</summary>
    public static IServiceCollection AddPaymentsAdministration(this IServiceCollection services) =>
        services.AddModuleDbContext<PaymentsDbContext>(PaymentsDbContext.SchemaName)
            .AddScoped<IPaymentStore, PaymentStore>()
            .AddScoped<CloseReviewHandler>();

    /// <summary>Submits and checks payments in the background. Needed only by the worker.</summary>
    public static IServiceCollection AddPaymentProcessing(this IServiceCollection services) =>
        services.AddHostedService<PaymentWorker>()
            .AddHostedService<RefundWorker>()
            .AddHostedService<PaymentsMaintenance>();
}
