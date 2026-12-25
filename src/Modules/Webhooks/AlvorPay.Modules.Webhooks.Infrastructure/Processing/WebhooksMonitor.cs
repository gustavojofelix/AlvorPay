using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Processing;
using AlvorPay.Modules.Webhooks.Domain;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Processing;

/// <summary>Measures the backlog once a minute.</summary>
public sealed class WebhooksMonitor(
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    WebhooksTelemetry telemetry,
    ILogger<WebhooksMonitor> logger) : PeriodicTask(TimeSpan.FromMinutes(1), logger)
{
    public override async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Webhook monitoring");
        DbSet<WebhookDelivery> deliveries = scope.ServiceProvider.GetRequiredService<WebhooksDbContext>().Deliveries;
        DateTimeOffset now = timeProvider.GetUtcNow();
        long dead = await deliveries.LongCountAsync(
            delivery => delivery.Status == DeliveryStatus.Dead, cancellationToken);
        DateTimeOffset? oldest = await deliveries.MinAsync(delivery => delivery.NextAttemptAt, cancellationToken);
        telemetry.RecordBacklog(dead, oldest < now ? now - oldest.Value : TimeSpan.Zero);
    }
}
