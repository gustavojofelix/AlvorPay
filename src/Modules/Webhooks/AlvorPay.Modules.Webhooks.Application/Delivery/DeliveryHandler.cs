using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Webhooks.Domain;

namespace AlvorPay.Modules.Webhooks.Application.Delivery;

/// <summary>The two saved steps around a delivery attempt. Sending happens between them, with no transaction.</summary>
public sealed class DeliveryHandler(IWebhookStore store, WebhookOptions options, TimeProvider timeProvider)
{
    private const int MaxExtraDelayPercent = 20;

    /// <summary>Claims a due delivery and saves the attempt.</summary>
    /// <returns>Whether anything was due, and what to send, if anything.</returns>
    public async Task<(bool IsBusy, DeliveryWork? Work)> BeginAsync(CancellationToken cancellationToken)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        WebhookDelivery? delivery =
            await store.LockDueDeliveryAsync(options.MaxConcurrencyPerEndpoint, now, cancellationToken);
        if (delivery is null)
        {
            return (false, null);
        }

        WebhookEndpoint endpoint = await store.FindEndpointAsync(delivery.EndpointId, cancellationToken)
            ?? throw new InvalidOperationException($"Webhook {delivery.EndpointId} no longer exists.");
        WebhookAttempt? attempt = delivery.Begin(endpoint.IsActive, options.Lease, now);
        Result saved = await store.SaveAsync(cancellationToken);
        if (!saved.IsSuccess)
        {
            throw new InvalidOperationException($"Delivery {delivery.Id} was not claimed: {saved.Error.Code}.");
        }

        return (true, attempt is null
            ? null
            : new DeliveryWork(
                delivery.Id,
                attempt.Id,
                delivery.MerchantId,
                delivery.EventId,
                endpoint.Url,
                delivery.Payload,
                [.. endpoint.ActiveSecrets]));
    }

    /// <summary>Saves the result and schedules the next attempt if there is one.</summary>
    /// <returns>A conflict when the delivery changed at the same time. Call again in a new unit of work.</returns>
    public async Task<Result> RecordAsync(
        DeliveryWork work,
        AttemptResult result,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(work);
        WebhookDelivery delivery = await store.FindDeliveryAsync(work.DeliveryId, cancellationToken)
            ?? throw new InvalidOperationException($"Delivery {work.DeliveryId} no longer exists.");
#pragma warning disable CA5394 // Spreads out retries. Nobody gains anything by predicting it.
        delivery.Record(work.AttemptId, result, Random.Shared.Next(MaxExtraDelayPercent + 1), timeProvider.GetUtcNow());
#pragma warning restore CA5394
        return await store.SaveAsync(cancellationToken);
    }
}
