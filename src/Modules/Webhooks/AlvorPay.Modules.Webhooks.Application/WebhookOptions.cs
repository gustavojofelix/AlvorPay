namespace AlvorPay.Modules.Webhooks.Application;

public sealed class WebhookOptions
{
    public const string SectionName = "Webhooks";

    /// <summary>Encryption key ID to a 256-bit key in Base64. Keep old keys while any secret uses them.</summary>
    public Dictionary<string, string> EncryptionKeys { get; } = [];

    /// <summary>The ID of the key that encrypts new secrets.</summary>
    public string ActiveEncryptionKey { get; set; } = string.Empty;

    /// <summary>How long a merchant has to answer.</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary>How long a delivery is reserved for the worker sending it. Must exceed the timeout.</summary>
    public TimeSpan Lease { get; set; } = TimeSpan.FromMinutes(1);

    public TimeSpan PollingInterval { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>Deliveries that one worker process sends at the same time.</summary>
    public int MaxConcurrency { get; set; } = 16;

    /// <summary>Deliveries sent to one endpoint at the same time.</summary>
    public int MaxConcurrencyPerEndpoint { get; set; } = 2;
}
