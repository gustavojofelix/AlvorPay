using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Webhooks.Domain;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints;

/// <param name="Status"><c>PENDING</c>, <c>DELIVERED</c>, <c>DEAD</c> or <c>CANCELLED</c>.</param>
/// <param name="AttemptCount">Attempts since it was created or last sent again by a person.</param>
public sealed record WebhookDeliveryResponse(
    Guid Id,
    Guid WebhookId,
    Guid EventId,
    string EventType,
    Guid PaymentId,
    Guid? RefundId,
    string Status,
    int AttemptCount,
    DateTimeOffset CreatedAt,
    DateTimeOffset? NextAttemptAt,
    DateTimeOffset? FinishedAt)
{
    public static WebhookDeliveryResponse From(WebhookDelivery delivery)
    {
        ArgumentNullException.ThrowIfNull(delivery);
        return new WebhookDeliveryResponse(
            delivery.Id,
            delivery.EndpointId,
            delivery.EventId,
            delivery.EventType,
            delivery.PaymentId,
            delivery.RefundId,
            delivery.Status.ToText(),
            delivery.AttemptCount,
            delivery.CreatedAt,
            delivery.NextAttemptAt,
            delivery.FinishedAt);
    }
}
