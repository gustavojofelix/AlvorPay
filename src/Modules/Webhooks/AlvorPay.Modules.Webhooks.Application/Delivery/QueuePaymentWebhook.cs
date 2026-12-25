using System.Text.Json;
using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Webhooks.Domain;

namespace AlvorPay.Modules.Webhooks.Application.Delivery;

/// <summary>
/// Turns a finished payment into a delivery, if the application has a webhook. The caller saves it together
/// with the inbox record, so a repeated event creates nothing.
/// </summary>
public sealed class QueuePaymentWebhook(IWebhookStore store, TimeProvider timeProvider)
    : IIntegrationEventHandler<PaymentFinished>
{
    public async Task HandleAsync(PaymentFinished integrationEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);
        if (integrationEvent.ApplicationId is not { } applicationId)
        {
            throw new PermanentMessageException("The event names no application.");
        }

        WebhookEndpoint? endpoint = await store.FindActiveEndpointAsync(applicationId, cancellationToken);
        if (endpoint is null)
        {
            return;
        }

        string type = $"payment.{integrationEvent.Status.ToLowerInvariant()}";
        string payload = JsonSerializer.Serialize(
            new
            {
                integrationEvent.Id,
                Type = type,
                ApiVersion = "v1",
                CreatedAt = integrationEvent.OccurredAt.UtcDateTime,
                Data = new { integrationEvent.PaymentId, integrationEvent.Status },
            },
            JsonSerializerOptions.Web);
        store.Add(WebhookDelivery.Create(endpoint, integrationEvent.Id, type, payload, timeProvider.GetUtcNow()));
    }
}
