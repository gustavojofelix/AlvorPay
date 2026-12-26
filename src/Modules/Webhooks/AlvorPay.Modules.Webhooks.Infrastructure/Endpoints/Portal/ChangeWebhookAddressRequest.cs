namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class ChangeWebhookAddressRequest
{
    public Guid WebhookId { get; set; }

    public string? Url { get; set; }
}
