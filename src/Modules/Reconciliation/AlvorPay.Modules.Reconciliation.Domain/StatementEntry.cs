namespace AlvorPay.Modules.Reconciliation.Domain;

/// <summary>One line of a statement exactly as it was read. It is never changed.</summary>
public sealed class StatementEntry
{
    public required Guid Id { get; init; }

    public required Guid BatchId { get; init; }

    /// <summary>The provider's ID of the line.</summary>
    public required string EntryId { get; init; }

    public required ItemKind Kind { get; init; }

    public required string Reference { get; init; }

    public string? ProviderReference { get; init; }

    public required long AmountMinorUnits { get; init; }

    public required string CurrencyCode { get; init; }

    public required DateTimeOffset OccurredAt { get; init; }
}
