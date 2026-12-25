using AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;

/// <summary>Runs <see cref="OutboxProcessor{TContext}"/> until the host stops, surviving any failure.</summary>
public sealed partial class OutboxDispatcher<TContext>(
    OutboxProcessor<TContext> processor,
    IOptions<MessagingOptions> options,
    ILogger<OutboxDispatcher<TContext>> logger) : BackgroundService
    where TContext : DbContext
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            TimeSpan delay = options.Value.OutboxPollingInterval;
            try
            {
                int published = await processor.ProcessBatchAsync(stoppingToken);
                if (published == options.Value.OutboxBatchSize)
                {
                    delay = TimeSpan.Zero;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (BrokerUnavailableException exception)
            {
                LogBrokerUnavailable(logger, exception, typeof(TContext).Name);
                delay = options.Value.ReconnectDelay;
            }
#pragma warning disable CA1031 // The dispatcher must keep running whatever fails; stopping would strand messages.
            catch (Exception exception)
            {
                LogFailed(logger, exception, typeof(TContext).Name);
                delay = options.Value.ReconnectDelay;
            }
#pragma warning restore CA1031

            await RecordBacklogAsync(stoppingToken);
            await Task.Delay(delay, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    private async Task RecordBacklogAsync(CancellationToken stoppingToken)
    {
        try
        {
            await processor.RecordBacklogAsync(stoppingToken);
        }
#pragma warning disable CA1031 // A failed measurement must not stop publishing.
        catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
        {
            LogFailed(logger, exception, typeof(TContext).Name);
        }
        catch (OperationCanceledException)
        {
            // The host is stopping.
        }
#pragma warning restore CA1031
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "RabbitMQ is unavailable; the outbox of {Context} is waiting")]
    private static partial void LogBrokerUnavailable(ILogger logger, Exception exception, string context);

    [LoggerMessage(Level = LogLevel.Error, Message = "An outbox pass for {Context} failed and will be repeated")]
    private static partial void LogFailed(ILogger logger, Exception exception, string context);
}
