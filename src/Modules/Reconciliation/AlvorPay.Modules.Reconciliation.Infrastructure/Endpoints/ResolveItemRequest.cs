namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class ResolveItemRequest
{
    public Guid Id { get; set; }

    /// <summary>What was found and done. Never include personal data.</summary>
    public string? Resolution { get; set; }
}
