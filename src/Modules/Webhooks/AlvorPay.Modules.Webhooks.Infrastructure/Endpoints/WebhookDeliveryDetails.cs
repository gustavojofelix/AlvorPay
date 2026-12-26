using AlvorPay.Modules.Webhooks.Domain;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints;

/// <param name="Delivery">The delivery as lists show it.</param>
/// <param name="Url">Where it is sent.</param>
/// <param name="Payload">The exact text that is signed and sent.</param>
/// <param name="Attempts">Every attempt, oldest first.</param>
public sealed record WebhookDeliveryDetails(
    WebhookDeliveryResponse Delivery,
    string Url,
    string Payload,
    IReadOnlyList<WebhookAttemptResponse> Attempts)
{
    public static WebhookDeliveryDetails From(WebhookDelivery delivery, string url)
    {
        ArgumentNullException.ThrowIfNull(delivery);
        return new WebhookDeliveryDetails(
            WebhookDeliveryResponse.From(delivery),
            url,
            delivery.Payload,
            [
                .. delivery.Attempts.OrderBy(attempt => attempt.StartedAt).Select(attempt =>
                    new WebhookAttemptResponse(
                        attempt.Id,
                        attempt.StartedAt,
                        attempt.DurationMilliseconds,
                        attempt.ResponseStatus,
                        attempt.ResponseBody,
                        attempt.Error)),
            ]);
    }
}
