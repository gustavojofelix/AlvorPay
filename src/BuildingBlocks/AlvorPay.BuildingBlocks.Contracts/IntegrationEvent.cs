namespace AlvorPay.BuildingBlocks.Contracts;

/// <summary>
/// Something that happened in one module and that others may react to. Delivery is at least once
/// and unordered. Never include secrets or full personal data.
/// </summary>
/// <remarks>
/// The ID and time are required so that a message without them is rejected. A generated default
/// would give each redelivery a new ID and defeat duplicate detection.
/// </remarks>
public abstract record IntegrationEvent
{
    public required Guid Id { get; init; }

    public required DateTimeOffset OccurredAt { get; init; }

    public Guid? MerchantId { get; init; }

    public Guid? ApplicationId { get; init; }
}
