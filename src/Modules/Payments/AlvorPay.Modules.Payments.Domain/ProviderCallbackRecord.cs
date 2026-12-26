namespace AlvorPay.Modules.Payments.Domain;

/// <summary>A verified message from a provider that was applied, so that a repeat has no effect.</summary>
public sealed class ProviderCallbackRecord
{
    public required string ProviderCode { get; init; }

    /// <summary>The provider's own ID of the message.</summary>
    public required string EventId { get; init; }

    public required Guid PaymentId { get; init; }

    public required PaymentOutcome Outcome { get; init; }

    public required DateTimeOffset ReceivedAt { get; init; }
}
