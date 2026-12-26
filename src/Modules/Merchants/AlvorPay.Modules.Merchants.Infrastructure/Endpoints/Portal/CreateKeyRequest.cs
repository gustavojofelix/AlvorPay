namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class CreateKeyRequest
{
    public Guid ApplicationId { get; set; }

    /// <summary>What the key may be used for, such as payments:read. All that a key can do, if left out.</summary>
    public IReadOnlyList<string>? Scopes { get; set; }
}
