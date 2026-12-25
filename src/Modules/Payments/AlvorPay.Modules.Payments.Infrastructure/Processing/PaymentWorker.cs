using AlvorPay.Modules.Payments.Application;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Payments.Infrastructure.Processing;

/// <summary>Keeps processing due payments, several at a time, so one slow provider call does not hold up others.</summary>
public sealed partial class PaymentWorker(
    PaymentProcessor processor,
    PaymentOptions options,
    ILogger<PaymentWorker> logger) : BackgroundService
{
    private static readonly TimeSpan DelayAfterFailure = TimeSpan.FromSeconds(5);

    protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
        Task.WhenAll(Enumerable.Range(0, options.MaxConcurrency).Select(_ => RunAsync(stoppingToken)));

    private async Task RunAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            TimeSpan delay = options.PollingInterval;
            try
            {
                if (await processor.ProcessNextAsync(stoppingToken))
                {
                    continue;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
#pragma warning disable CA1031 // Processing must continue. The failed payment is picked up again later.
            catch (Exception exception)
            {
                LogFailed(logger, exception);
                delay = DelayAfterFailure;
            }
#pragma warning restore CA1031

            await Task.Delay(delay, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "A payment could not be processed and will be picked up again")]
    private static partial void LogFailed(ILogger logger, Exception exception);
}
