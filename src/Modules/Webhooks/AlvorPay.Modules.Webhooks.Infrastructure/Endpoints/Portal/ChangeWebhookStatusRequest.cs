namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class ChangeWebhookStatusRequest
{
    public Guid WebhookId { get; set; }

    /// <summary>ACTIVE or PAUSED.</summary>
    public string? Status { get; set; }
}
