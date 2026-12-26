namespace AlvorPay.Modules.Audit.Infrastructure;

/// <summary>One recorded action. The database refuses updates and deletes.</summary>
/// <remarks>
/// It has no tenant filter, because platform actions have no merchant. Anything that shows entries to a
/// merchant must filter by <see cref="MerchantId"/>.
/// </remarks>
public sealed class AuditEntry
{
    /// <summary>The ID of the event that reported the action.</summary>
    public required Guid Id { get; init; }

    public required DateTimeOffset OccurredAt { get; init; }

    public required DateTimeOffset RecordedAt { get; init; }

    public Guid? MerchantId { get; init; }

    public required string Actor { get; init; }

    public required string Origin { get; init; }

    public required string Action { get; init; }

    public required string ResourceType { get; init; }

    public required Guid ResourceId { get; init; }

    public string? IpAddress { get; init; }

    public string? CorrelationId { get; init; }

    /// <summary>What changed, as a JSON object with short text values.</summary>
    public string? Details { get; init; }
}
