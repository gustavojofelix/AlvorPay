using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Processing;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Payments.Infrastructure.Processing;

/// <summary>Once a minute, measures the backlog and removes expired idempotency keys.</summary>
public sealed class PaymentsMaintenance(
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    PaymentsTelemetry telemetry,
    ILogger<PaymentsMaintenance> logger) : PeriodicTask(TimeSpan.FromMinutes(1), logger)
{
    public override async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Payments maintenance");
        PaymentsDbContext context = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
        DateTimeOffset now = timeProvider.GetUtcNow();
        await context.IdempotencyRecords.Where(record => record.ExpiresAt <= now)
            .ExecuteDeleteAsync(cancellationToken);
        long openReviews = await context.Reviews.LongCountAsync(review => review.ClosedAt == null, cancellationToken);
        DateTimeOffset? oldest = await context.Payments.MinAsync(payment => payment.NextActionAt, cancellationToken);
        DateTimeOffset? oldestRefund =
            await context.Refunds.MinAsync(refund => refund.NextActionAt, cancellationToken);
        oldest = oldestRefund < (oldest ?? DateTimeOffset.MaxValue) ? oldestRefund : oldest;
        telemetry.RecordBacklog(openReviews, oldest < now ? now - oldest.Value : TimeSpan.Zero);
    }
}
