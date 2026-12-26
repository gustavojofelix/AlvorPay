using System.Net;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Webhooks.Application;
using AlvorPay.Modules.Webhooks.Application.Administration;
using AlvorPay.Modules.Webhooks.Application.Delivery;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using AlvorPay.Modules.Webhooks.Infrastructure.Processing;
using AlvorPay.Modules.Webhooks.Infrastructure.Sending;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Webhooks.Infrastructure;

public static class WebhooksModule
{
    public const string PaymentFinishedQueue = "webhooks.payment-finished";
    public const string PaymentProgressedQueue = "webhooks.payment-progressed";
    public const string RefundStatusChangedQueue = "webhooks.refund-status-changed";

    /// <summary>
    /// Adds what administrative commands need. A missing encryption key matters only to commands that use
    /// one, so the others still work. The host must also add the Merchants module.
    /// </summary>
    public static IServiceCollection AddWebhooksModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        WebhookOptions options = new();
        configuration.GetSection(WebhookOptions.SectionName).Bind(options);
        services.AddSingleton(options);
        services.TryAddSingleton(TimeProvider.System);
        services.AddModuleDbContext<WebhooksDbContext>(WebhooksDbContext.SchemaName);
        services.AddScoped<IWebhookStore, WebhookStore>();
        services.AddSingleton<ISecretProtector, AesSecretProtector>();
        services.AddScoped<WebhookAdministration>();
        return services;
    }

    /// <summary>
    /// Stops the host at startup when an encryption key is missing or malformed. For hosts that let
    /// merchants register webhooks.
    /// </summary>
    /// <exception cref="InvalidOperationException">A key is missing or malformed.</exception>
    public static IServiceCollection RequireWebhookKeys(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        WebhookOptions options = new();
        configuration.GetSection(WebhookOptions.SectionName).Bind(options);
        AesSecretProtector.Validate(options);
        return services;
    }

    /// <summary>Adds what sends webhooks, without starting it.</summary>
    /// <exception cref="InvalidOperationException">An encryption key or a time limit is wrong.</exception>
    public static IServiceCollection AddWebhookSending(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        WebhookOptions options = new();
        configuration.GetSection(WebhookOptions.SectionName).Bind(options);
        AesSecretProtector.Validate(options);
        if (options.Lease < 2 * options.Timeout)
        {
            throw new InvalidOperationException(
                $"{WebhookOptions.SectionName}:{nameof(options.Lease)} must be at least twice the timeout.");
        }

        services.AddScoped<DeliveryHandler>();
        services.AddMetrics();
        services.AddSingleton<WebhooksTelemetry>();
        services.AddSingleton<WebhookProcessor>();
        services.AddSingleton(provider => new WebhookSender(
            WebhookHttpHandler.Create(Dns.GetHostAddressesAsync, PublicAddress.IsPublic),
            provider.GetRequiredService<ISecretProtector>(),
            provider.GetRequiredService<WebhookOptions>(),
            provider.GetRequiredService<TimeProvider>(),
            provider.GetRequiredService<ILogger<WebhookSender>>()));
        return services;
    }

    /// <summary>Queues and sends webhooks in the background. Needed only by the worker.</summary>
    public static IServiceCollection AddWebhookProcessing(this IServiceCollection services) => services
        .AddIntegrationEventConsumer<WebhooksDbContext, PaymentFinished, QueuePaymentWebhook>(PaymentFinishedQueue)
        .AddIntegrationEventConsumer<WebhooksDbContext, PaymentProgressed, QueuePaymentWebhook>(PaymentProgressedQueue)
        .AddIntegrationEventConsumer<WebhooksDbContext, RefundStatusChanged, QueuePaymentWebhook>(
            RefundStatusChangedQueue)
        .AddHostedService<WebhookWorker>()
        .AddHostedService<WebhooksMonitor>();
}
