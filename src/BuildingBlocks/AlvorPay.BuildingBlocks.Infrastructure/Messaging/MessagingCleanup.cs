using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Inbox;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging;

/// <summary>Removes old published events and inbox records from one module, every hour.</summary>
public sealed partial class MessagingCleanup<TContext>(
    IServiceScopeFactory scopeFactory,
    IOptions<MessagingOptions> options,
    TimeProvider timeProvider,
    ILogger<MessagingCleanup<TContext>> logger) : BackgroundService
    where TContext : DbContext
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    public async Task RunOnceAsync(CancellationToken cancellationToken)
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

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
#pragma warning disable CA1031 // The clean-up is repeated, so one failure does not matter.
            catch (Exception exception)
            {
                if (!stoppingToken.IsCancellationRequested)
                {
                    LogFailed(logger, exception);
                }
            }
#pragma warning restore CA1031

            await Task.Delay(Interval, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Messaging clean-up failed and will be repeated")]
    private static partial void LogFailed(ILogger logger, Exception exception);
}
