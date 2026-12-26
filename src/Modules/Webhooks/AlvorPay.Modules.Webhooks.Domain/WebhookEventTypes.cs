namespace AlvorPay.Modules.Webhooks.Domain;

/// <summary>The events that a webhook can receive. The names are part of the public contract.</summary>
public static class WebhookEventTypes
{
    /// <summary>What a webhook receives when nobody chose: only the final results of payments.</summary>
    public static IReadOnlyList<string> Default { get; } =
        ["payment.succeeded", "payment.failed", "payment.expired", "payment.cancelled"];

    public static IReadOnlyList<string> All { get; } =
    [
        "payment.created", "payment.pending", "payment.processing", .. Default,
        "refund.created", "refund.processing", "refund.succeeded", "refund.failed",
    ];
}
