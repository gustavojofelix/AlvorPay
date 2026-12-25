using AlvorPay.Modules.Webhooks.Domain;

namespace AlvorPay.Modules.Webhooks.Application.Delivery;

/// <summary>One saved attempt that a worker must now make.</summary>
/// <param name="Secrets">Every active secret, still encrypted.</param>
public sealed record DeliveryWork(
    Guid DeliveryId,
    Guid AttemptId,
    Guid MerchantId,
    Guid EventId,
    string Url,
    string Payload,
    IReadOnlyList<WebhookSecret> Secrets);
