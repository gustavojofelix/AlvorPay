using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Payments.Infrastructure.Processing;

/// <summary>Once a minute, measures the backlog and removes expired idempotency keys.</summary>
public sealed partial class PaymentsMaintenance(
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    PaymentsTelemetry telemetry,
    ILogger<PaymentsMaintenance> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    public async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Payments maintenance");
        PaymentsDbContext context = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
        DateTimeOffset now = timeProvider.GetUtcNow();
        await context.IdempotencyRecords.Where(record => record.ExpiresAt <= now)
            .ExecuteDeleteAsync(cancellationToken);
        long openReviews = await context.Reviews.LongCountAsync(review => review.ClosedAt == null, cancellationToken);
        DateTimeOffset? oldest = await context.Payments.MinAsync(payment => payment.NextActionAt, cancellationToken);
        telemetry.RecordBacklog(openReviews, oldest < now ? now - oldest.Value : TimeSpan.Zero);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
#pragma warning disable CA1031 // Maintenance is repeated, so one failure does not matter.
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                LogFailed(logger, exception);
            }
            catch (OperationCanceledException)
            {
                break;
            }
#pragma warning restore CA1031

            await Task.Delay(Interval, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Payments maintenance failed and will be repeated")]
    private static partial void LogFailed(ILogger logger, Exception exception);
}
