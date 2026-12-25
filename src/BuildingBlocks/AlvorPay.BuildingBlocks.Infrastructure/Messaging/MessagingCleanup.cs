using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Inbox;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.BuildingBlocks.Infrastructure.Processing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging;

/// <summary>Removes old published events and inbox records from one module, every hour.</summary>
public sealed class MessagingCleanup<TContext>(
    IServiceScopeFactory scopeFactory,
    IOptions<MessagingOptions> options,
    TimeProvider timeProvider,
    ILogger<MessagingCleanup<TContext>> logger) : PeriodicTask(TimeSpan.FromHours(1), logger)
    where TContext : DbContext
{
    public override async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        TContext context = scope.ServiceProvider.GetRequiredService<TContext>();
        DateTimeOffset now = timeProvider.GetUtcNow();
        DateTimeOffset publishedBefore = now - options.Value.OutboxRetention;
        DateTimeOffset processedBefore = now - options.Value.InboxRetention;
        await context.Set<OutboxMessage>().Where(message => message.PublishedAt < publishedBefore)
            .ExecuteDeleteAsync(cancellationToken);
        await context.Set<InboxMessage>().Where(message => message.ProcessedAt < processedBefore)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
