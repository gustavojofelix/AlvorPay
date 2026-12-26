using AlvorPay.BuildingBlocks.Domain.Results;

namespace AlvorPay.Modules.Reconciliation.Domain;

/// <summary>
/// The comparison of one payment or refund with the provider's statement. Only staff see it, because an
/// unexpected line belongs to no merchant.
/// </summary>
public sealed class ReconciliationItem
{
    public const int MaxResolutionLength = 1000;

    public required Guid Id { get; init; }

    public required Guid BatchId { get; init; }

    public required MatchResult Finding { get; init; }

    public required ItemKind Kind { get; init; }

    public required string Reference { get; init; }

    /// <summary>The line that it is about. Null when the provider lists nothing.</summary>
    public Guid? StatementEntryId { get; init; }

    public Guid? MerchantId { get; init; }

    public Guid? PaymentId { get; init; }

    public Guid? RefundId { get; init; }

    /// <summary>What AlvorPay has, in minor units.</summary>
    public long? ExpectedMinorUnits { get; init; }

    public string? ExpectedCurrency { get; init; }

    public string? ExpectedStatus { get; init; }

    /// <summary>What the provider says, in minor units.</summary>
    public long? ReportedMinorUnits { get; init; }

    public string? ReportedCurrency { get; init; }

    public DateTimeOffset? ResolvedAt { get; private set; }

    /// <summary>Who looked at it, such as <c>user:{ID}</c>.</summary>
    public string? ResolvedBy { get; private set; }

    public string? Resolution { get; private set; }

    public bool IsOpen => Finding != MatchResult.Matched && ResolvedAt is null;

    /// <summary>Explains a discrepancy. It never changes the payment.</summary>
    public Result Resolve(string resolution, string actor, DateTimeOffset now)
    {
        if (!IsOpen)
        {
            return Result.Failure(ReconciliationErrors.ItemNotOpen);
        }

        if (string.IsNullOrWhiteSpace(resolution) || resolution.Length > MaxResolutionLength)
        {
            return Result.Failure(ReconciliationErrors.InvalidResolution);
        }

        Resolution = resolution.Trim();
        ResolvedBy = actor;
        ResolvedAt = now;
        return Result.Success();
    }

    /// <summary>Takes over the explanation of the same discrepancy in an earlier batch of the same day.</summary>
    public void CopyResolution(ReconciliationItem earlier)
    {
        ArgumentNullException.ThrowIfNull(earlier);
        if (IsOpen && earlier.ResolvedAt is not null && IsSameFinding(earlier))
        {
            Resolution = earlier.Resolution;
            ResolvedBy = earlier.ResolvedBy;
            ResolvedAt = earlier.ResolvedAt;
        }
    }

    private bool IsSameFinding(ReconciliationItem other) =>
        Finding == other.Finding
        && Kind == other.Kind
        && Reference == other.Reference
        && ExpectedMinorUnits == other.ExpectedMinorUnits
        && ExpectedStatus == other.ExpectedStatus
        && ReportedMinorUnits == other.ReportedMinorUnits
        && ReportedCurrency == other.ReportedCurrency;
}
