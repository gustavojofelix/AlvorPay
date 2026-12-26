using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Domain;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

/// <param name="Provider">The code of the provider.</param>
/// <param name="Day">The Mozambican day that was compared.</param>
/// <param name="IsSimulated">The money never existed. Never present the result as a real settlement.</param>
/// <param name="Status"><c>PENDING</c>, <c>COMPLETED</c>, <c>FAILED</c> or <c>SUPERSEDED</c>.</param>
/// <param name="Entries">Lines in the statement.</param>
/// <param name="Matched">Lines on which both sides agree.</param>
/// <param name="Discrepancies">Everything else, whether or not it has been resolved since.</param>
public sealed record BatchResponse(
    Guid Id,
    string Provider,
    DateOnly Day,
    bool IsSimulated,
    string Status,
    string? FailureReason,
    int Entries,
    int Matched,
    int Discrepancies,
    DateTimeOffset CreatedAt,
    DateTimeOffset? FinishedAt)
{
    public static BatchResponse From(ReconciliationBatch batch)
    {
        ArgumentNullException.ThrowIfNull(batch);
        return new BatchResponse(
            batch.Id,
            batch.ProviderCode,
            batch.Day,
            batch.IsSimulated,
            batch.Status.ToText(),
            batch.FailureReason,
            batch.EntryCount,
            batch.MatchedCount,
            batch.DiscrepancyCount,
            batch.CreatedAt,
            batch.FinishedAt);
    }
}
