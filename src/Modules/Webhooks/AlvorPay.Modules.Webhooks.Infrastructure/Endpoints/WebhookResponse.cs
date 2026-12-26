using AlvorPay.Modules.Webhooks.Domain;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints;

/// <param name="Secrets">The active secrets. Their values are shown only when they are created.</param>
public sealed record WebhookResponse(
    Guid Id,
    Guid ApplicationId,
    string Url,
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
            endpoint.Events,
            endpoint.CreatedAt,
            [
                .. endpoint.ActiveSecrets.OrderBy(secret => secret.CreatedAt)
                    .Select(secret => new WebhookSecretResponse(secret.Id, secret.CreatedAt)),
            ]);
    }
}
