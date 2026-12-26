using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Webhooks.Domain;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Admin;

public sealed class WebhookOverviewEndpoint(WebhooksDbContext context, TimeProvider timeProvider)
    : EndpointWithoutRequest<WebhookOverviewResponse>
{
    public override void Configure()
    {
        Get("admin/dashboard/webhooks");
        Permissions(PlatformPermissions.DashboardRead);
        Summary(summary => summary.Summary = "Count webhooks and the deliveries that need attention");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        DateTimeOffset? oldest = await context.Deliveries.MinAsync(delivery => delivery.NextAttemptAt, ct);
        await Send.OkAsync(
            new WebhookOverviewResponse(
                await context.Endpoints.LongCountAsync(endpoint => endpoint.RemovedAt == null, ct),
                await context.Deliveries.LongCountAsync(row => row.Status == DeliveryStatus.Pending, ct),
                await context.Deliveries.LongCountAsync(row => row.Status == DeliveryStatus.Dead, ct),
                oldest < now ? (long)(now - oldest.Value).TotalSeconds : 0),
            ct);
    }
}
