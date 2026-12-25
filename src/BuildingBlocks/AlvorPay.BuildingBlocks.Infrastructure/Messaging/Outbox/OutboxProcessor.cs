using System.Diagnostics;
using System.Text;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;

/// <summary>Publishes one batch of a module's pending outbox messages.</summary>
public sealed partial class OutboxProcessor<TContext>(
    IServiceScopeFactory scopeFactory,
    IMessagePublisher publisher,
    TimeProvider timeProvider,
    IOptions<MessagingOptions> options,
    MessagingTelemetry telemetry,
    ILogger<OutboxProcessor<TContext>> logger)
    where TContext : DbContext
{
    /// <summary>
    /// Locks a batch, publishes it and records the outcome. Rows locked by another instance are
    /// skipped. A crash before commit publishes the batch again, which consumers tolerate.
    /// </summary>
    /// <returns>The number of messages published.</returns>
    /// <exception cref="BrokerUnavailableException">
    /// The broker cannot be reached. Messages already published in this batch are recorded first.
    /// </exception>
    public async Task<int> ProcessBatchAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        TContext context = scope.ServiceProvider.GetRequiredService<TContext>();
        await using IDbContextTransaction transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        List<OutboxMessage> batch = await LockPendingAsync(context, cancellationToken);
        int published = 0;
        BrokerUnavailableException? outage = null;
        foreach (OutboxMessage message in batch)
        {
            try
            {
                await PublishAsync(message, cancellationToken);
                message.MarkPublished(timeProvider.GetUtcNow());
                telemetry.RecordPublished(message.EventType);
                published++;
            }
            catch (MessageRefusedException exception)
            {
                message.MarkRefused(
                    timeProvider.GetUtcNow(),
                    options.Value.OutboxMaxRetryDelay,
                    exception.Message);
                telemetry.RecordPublishFailure(message.EventType);
                LogRefused(logger, exception, message.Id, message.EventType, message.Attempts);
            }
            catch (BrokerUnavailableException exception)
            {
                // An outage says nothing about this message, so it does not count as an attempt.
                outage = exception;
                break;
            }
        }

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return outage is null ? published : throw outage;
    }

    /// <summary>Reports how long the oldest unpublished message has waited.</summary>
    public async Task RecordBacklogAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        TContext context = scope.ServiceProvider.GetRequiredService<TContext>();
        DateTimeOffset? oldest = await context.Set<OutboxMessage>()
            .Where(message => message.PublishedAt == null)
            .MinAsync(message => (DateTimeOffset?)message.OccurredAt, cancellationToken);
        TimeSpan age = oldest is null ? TimeSpan.Zero : timeProvider.GetUtcNow() - oldest.Value;
        telemetry.RecordOutboxAge(typeof(TContext).Name, age);
    }

    private async Task<List<OutboxMessage>> LockPendingAsync(TContext context, CancellationToken cancellationToken)
    {
        IEntityType entityType = context.Model.FindEntityType(typeof(OutboxMessage))
            ?? throw new InvalidOperationException(
                $"{typeof(TContext).Name} does not call {nameof(MessagingModelBuilderExtensions.AddMessagingTables)}.");
        string table = context.GetService<ISqlGenerationHelper>()
            .DelimitIdentifier(entityType.GetTableName()!, entityType.GetSchema());
        string sql =
            $$"""
            SELECT * FROM {{table}}
            WHERE published_at IS NULL AND (next_attempt_at IS NULL OR next_attempt_at <= {0})
            ORDER BY occurred_at, id
            LIMIT {1}
            FOR UPDATE SKIP LOCKED
            """;

        // Only the quoted table name from the EF Core model is interpolated; values are parameters.
        return await context.Set<OutboxMessage>()
            .FromSqlRaw(sql, timeProvider.GetUtcNow(), options.Value.OutboxBatchSize)
            .AsTracking()
            .ToListAsync(cancellationToken);
    }

    private async Task PublishAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        string routingKey = EventDescriptor.BuildRoutingKey(message.EventType, message.EventVersion);
        ActivityContext.TryParse(message.TraceParent, null, out ActivityContext parent);
        using Activity? activity = MessagingTelemetry.ActivitySource.StartActivity(
            $"publish {routingKey}",
            ActivityKind.Producer,
            parent);

        await publisher.PublishAsync(
            new BrokerMessage(
                RabbitMqTopology.EventsExchange,
                routingKey,
                message.Id.ToString(),
                message.EventType,
                message.EventVersion,
                Encoding.UTF8.GetBytes(message.Payload),
                message.OccurredAt,
                activity?.Id ?? message.TraceParent),
            cancellationToken);
    }

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "The broker refused outbox message {MessageId} of type {EventType} on attempt {Attempt}")]
    private static partial void LogRefused(
        ILogger logger, Exception exception, Guid messageId, string eventType, int attempt);
}
