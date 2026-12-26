using System.Text.Json;
using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Webhooks.Domain;

namespace AlvorPay.Modules.Webhooks.Application.Delivery;

/// <summary>
/// Turns what happened to a payment or refund into a delivery, if the application has a webhook that wants it.
/// The caller saves it together with the inbox record, so a repeated event creates nothing.
/// </summary>
public sealed class QueuePaymentWebhook(IWebhookStore store, TimeProvider timeProvider)
    : IIntegrationEventHandler<PaymentFinished>,
        IIntegrationEventHandler<PaymentProgressed>,
        IIntegrationEventHandler<RefundStatusChanged>
{
    public Task HandleAsync(PaymentFinished integrationEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);
        return QueuePaymentAsync(
            integrationEvent, integrationEvent.PaymentId, integrationEvent.Status, cancellationToken);
    }

    public Task HandleAsync(PaymentProgressed integrationEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);
        return QueuePaymentAsync(
            integrationEvent, integrationEvent.PaymentId, integrationEvent.Status, cancellationToken);
    }

    public Task HandleAsync(RefundStatusChanged integrationEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);
        string type = integrationEvent.Status == "PENDING"
            ? "refund.created"
            : $"refund.{integrationEvent.Status.ToLowerInvariant()}";
        return QueueAsync(
            integrationEvent,
            type,
            integrationEvent.PaymentId,
            integrationEvent.RefundId,
            new { integrationEvent.RefundId, integrationEvent.PaymentId, integrationEvent.Status },
            cancellationToken);
    }

    private Task QueuePaymentAsync(
        IntegrationEvent source,
        Guid paymentId,
        string status,
        CancellationToken cancellationToken) =>
        QueueAsync(
            source,
            $"payment.{status.ToLowerInvariant()}",
            paymentId,
            refundId: null,
            new { PaymentId = paymentId, Status = status },
            cancellationToken);

    private async Task QueueAsync<TData>(
        IntegrationEvent source,
        string type,
        Guid paymentId,
        Guid? refundId,
        TData data,
        CancellationToken cancellationToken)
    {
        if (source.ApplicationId is not { } applicationId)
        {
            throw new PermanentMessageException("The event names no application.");
        }

        WebhookEndpoint? endpoint = await store.FindActiveEndpointAsync(applicationId, cancellationToken);
        if (endpoint?.Events.Contains(type) != true)
        {
            return;
        }

        string payload = JsonSerializer.Serialize(
            new { source.Id, Type = type, ApiVersion = "v1", CreatedAt = source.OccurredAt.UtcDateTime, Data = data },
            JsonSerializerOptions.Web);
        store.Add(WebhookDelivery.Create(
            endpoint, source.Id, type, paymentId, refundId, payload, timeProvider.GetUtcNow()));
    }
}
