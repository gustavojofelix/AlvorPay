namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class ChooseWebhookEventsRequest
{
    public Guid WebhookId { get; set; }

    public IReadOnlyList<string>? Events { get; set; }
}
