using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Webhooks.Domain;

namespace AlvorPay.Modules.Webhooks.Application;

/// <summary>Stored endpoints and deliveries. One instance serves one unit of work.</summary>
public interface IWebhookStore
{
    IOutbox Outbox { get; }

    /// <summary>Finds an endpoint with its secrets, even if it was removed.</summary>
    Task<WebhookEndpoint?> FindEndpointAsync(Guid endpointId, CancellationToken cancellationToken);

    Task<WebhookEndpoint?> FindActiveEndpointAsync(Guid applicationId, CancellationToken cancellationToken);

    /// <summary>Finds a delivery with its attempts.</summary>
    Task<WebhookDelivery?> FindDeliveryAsync(Guid deliveryId, CancellationToken cancellationToken);

    /// <summary>
    /// Starts a transaction and locks one due delivery. It skips endpoints that already have
    /// <paramref name="maxPerEndpoint"/> deliveries under way, so a slow one cannot occupy every worker.
    /// </summary>
    Task<WebhookDelivery?> LockDueDeliveryAsync(
        int maxPerEndpoint,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    void Add(WebhookEndpoint endpoint);

    void Add(WebhookDelivery delivery);

    /// <summary>Saves everything and commits the transaction, if one was started.</summary>
    Task<Result> SaveAsync(CancellationToken cancellationToken);
}
