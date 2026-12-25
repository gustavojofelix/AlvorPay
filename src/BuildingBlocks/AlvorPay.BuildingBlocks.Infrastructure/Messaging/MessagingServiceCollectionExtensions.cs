using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Consuming;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Inbox;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;
using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging;

public static class MessagingServiceCollectionExtensions
{
    /// <summary>Adds the broker connection and publisher. Needed only by hosts that talk to RabbitMQ.</summary>
    public static IServiceCollection AddRabbitMqMessaging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        services.AddOptions<RabbitMqOptions>()
            .Bind(configuration.GetSection(RabbitMqOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<MessagingOptions>()
            .Bind(configuration.GetSection(MessagingOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddMetrics();
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<MessagingTelemetry>();
        services.TryAddSingleton<RabbitMqConnection>();
        services.TryAddSingleton<IMessagePublisher, RabbitMqPublisher>();
        services.AddHealthChecks().AddCheck<RabbitMqHealthCheck>("rabbitmq", tags: ["ready"]);
        return services;
    }

    /// <summary>Lets a module write events to the outbox in its own context. Does not need the broker.</summary>
    public static IServiceCollection AddOutbox<TContext>(this IServiceCollection services)
        where TContext : DbContext
    {
        services.TryAddScoped<Outbox<TContext>>();
        return services;
    }

    /// <summary>Publishes a module's outbox in the background.</summary>
    public static IServiceCollection AddOutboxDispatcher<TContext>(this IServiceCollection services)
        where TContext : DbContext
    {
        services.TryAddSingleton<OutboxProcessor<TContext>>();
        services.AddHostedService<OutboxDispatcher<TContext>>();
        return services;
    }

    /// <summary>Removes old published events and inbox records of a module in the background.</summary>
    public static IServiceCollection AddMessagingCleanup<TContext>(this IServiceCollection services)
        where TContext : DbContext
    {
        services.TryAddSingleton<MessagingCleanup<TContext>>();
        services.AddHostedService(provider => provider.GetRequiredService<MessagingCleanup<TContext>>());
        return services;
    }

    /// <summary>
    /// Consumes one event type from a durable queue. The queue name also identifies the consumer in the
    /// inbox, so renaming it makes past events look new.
    /// </summary>
    public static IServiceCollection AddIntegrationEventConsumer<TContext, TEvent, THandler>(
        this IServiceCollection services,
        string queueName)
        where TContext : DbContext
        where TEvent : IntegrationEvent
        where THandler : class, IIntegrationEventHandler<TEvent>
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(queueName);
        services.AddTenancy();
        services.TryAddScoped<THandler>();
        services.TryAddSingleton<InboxProcessor<TContext, TEvent, THandler>>();
        services.AddSingleton(new ConsumerQueue(queueName, EventDescriptor.For(typeof(TEvent)).RoutingKey));

        // AddHostedService<T> registers a type once, which would drop a second queue for the same handler.
        services.AddSingleton<IHostedService>(provider => new IntegrationEventConsumer<TContext, TEvent, THandler>(
            queueName,
            provider.GetRequiredService<InboxProcessor<TContext, TEvent, THandler>>(),
            provider.GetRequiredService<RabbitMqConnection>(),
            provider.GetRequiredService<IMessagePublisher>(),
            provider.GetRequiredService<IOptions<MessagingOptions>>(),
            provider.GetRequiredService<MessagingTelemetry>(),
            provider.GetRequiredService<ILogger<IntegrationEventConsumer<TContext, TEvent, THandler>>>()));
        return services;
    }
}
