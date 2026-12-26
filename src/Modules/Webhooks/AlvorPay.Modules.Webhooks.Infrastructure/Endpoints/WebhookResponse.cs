using AlvorPay.Modules.Webhooks.Domain;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints;

/// <param name="Id">The webhook.</param>
/// <param name="ApplicationId">The application it belongs to.</param>
/// <param name="Url">Where webhooks are sent.</param>
/// <param name="Status"><c>ACTIVE</c>, or <c>PAUSED</c> while deliveries wait.</param>
/// <param name="Events">What it hears about.</param>
/// <param name="CreatedAt">When it was registered.</param>
/// <param name="Secrets">The active secrets. Their values are shown only when they are created.</param>
public sealed record WebhookResponse(
    Guid Id,
    Guid ApplicationId,
    string Url,
    string Status,
    IReadOnlyList<string> Events,
    DateTimeOffset CreatedAt,
    IReadOnlyList<WebhookSecretResponse> Secrets)
{
    public static WebhookResponse From(WebhookEndpoint endpoint)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        return new WebhookResponse(
            endpoint.Id,
            endpoint.ApplicationId,
            endpoint.Url,
            endpoint.PausedAt is null ? "ACTIVE" : "PAUSED",
            endpoint.Events,
            endpoint.CreatedAt,
            [
                .. endpoint.ActiveSecrets.OrderBy(secret => secret.CreatedAt)
                    .Select(secret => new WebhookSecretResponse(secret.Id, secret.CreatedAt)),
            ]);
    }
}
