using AlvorPay.Modules.Webhooks.Domain;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Persistence;

internal static class BacklogQueries
{
    /// <summary>
    /// When the delivery that waits longest was due. A paused webhook does not count, because its deliveries
    /// wait on purpose.
    /// </summary>
    public static Task<DateTimeOffset?> FindOldestDueAsync(
        this WebhooksDbContext context,
        CancellationToken cancellationToken) =>
        context.Deliveries
            .Where(delivery => !context.Endpoints.Any(endpoint =>
                endpoint.Id == delivery.EndpointId && endpoint.PausedAt != null && endpoint.RemovedAt == null))
            .MinAsync(delivery => delivery.NextAttemptAt, cancellationToken);
}
