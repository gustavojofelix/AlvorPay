namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class RegisterWebhookRequest
{
    public Guid ApplicationId { get; set; }

    /// <summary>An https address with a public domain name.</summary>
    public string? Url { get; set; }

    /// <summary>The events to receive. Without it, the four final results of a payment.</summary>
    public IReadOnlyList<string>? Events { get; set; }
}
