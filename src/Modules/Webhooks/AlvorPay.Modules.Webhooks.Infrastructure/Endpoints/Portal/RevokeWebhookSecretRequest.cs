namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class RevokeWebhookSecretRequest
{
    public Guid WebhookId { get; set; }

    public Guid SecretId { get; set; }
}
