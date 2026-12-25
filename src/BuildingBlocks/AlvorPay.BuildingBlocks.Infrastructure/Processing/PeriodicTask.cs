using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AlvorPay.BuildingBlocks.Infrastructure.Processing;

/// <summary>Repeats a small task, such as a clean-up. A failure is logged, and the task runs again next time.</summary>
public abstract partial class PeriodicTask(TimeSpan interval, ILogger logger) : BackgroundService
{
    public abstract Task RunOnceAsync(CancellationToken cancellationToken);

    protected sealed override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
#pragma warning disable CA1031 // The task is repeated, so one failure does not matter.
            catch (Exception exception)
            {
                if (!stoppingToken.IsCancellationRequested)
                {
                    LogFailed(logger, exception, GetType().Name);
                }
            }
#pragma warning restore CA1031

            await Task.Delay(interval, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "{Task} failed and will be repeated")]
    private static partial void LogFailed(ILogger logger, Exception exception, string task);
}
