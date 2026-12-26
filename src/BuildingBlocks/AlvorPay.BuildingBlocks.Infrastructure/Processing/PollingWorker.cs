using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AlvorPay.BuildingBlocks.Infrastructure.Processing;

/// <summary>
/// Keeps processing due work from the database, several items at a time, so one slow call does not hold up
/// the rest. Each item must be claimed in the database, because other workers do the same.
/// </summary>
public abstract partial class PollingWorker(
    int maxConcurrency,
    TimeSpan pollingInterval,
    ILogger logger,
    TimeProvider? timeProvider = null)
    : BackgroundService
{
    private static readonly TimeSpan DelayAfterFailure = TimeSpan.FromSeconds(5);

    private readonly TimeProvider _time = timeProvider ?? TimeProvider.System;
    private long _lastPass = (timeProvider ?? TimeProvider.System).GetTimestamp();

    /// <summary>How long ago it last handled an item, or found that nothing was due.</summary>
    public TimeSpan SinceLastPass => _time.GetElapsedTime(Interlocked.Read(ref _lastPass));

    /// <returns>False when nothing was due.</returns>
    protected abstract Task<bool> ProcessNextAsync(CancellationToken cancellationToken);

    protected sealed override Task ExecuteAsync(CancellationToken stoppingToken) =>
        Task.WhenAll(Enumerable.Range(0, maxConcurrency).Select(_ => RunAsync(stoppingToken)));

    private async Task RunAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            TimeSpan delay = pollingInterval;
            try
            {
                bool found = await ProcessNextAsync(stoppingToken);
                Interlocked.Exchange(ref _lastPass, _time.GetTimestamp());
                if (found)
                {
                    continue;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
#pragma warning disable CA1031 // Processing must continue. The failed item is picked up again later.
            catch (Exception exception)
            {
                LogFailed(logger, exception, GetType().Name);
                delay = DelayAfterFailure;
            }
#pragma warning restore CA1031

            await Task.Delay(delay, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "{Worker} could not process an item and will pick it up again")]
    private static partial void LogFailed(ILogger logger, Exception exception, string worker);
}
