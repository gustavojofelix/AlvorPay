namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

/// <param name="OpenDiscrepancies">What nobody has explained yet.</param>
/// <param name="FailedDays">Days without a statement that nobody has compared since.</param>
/// <param name="LastCompletedAt">When the latest comparison finished.</param>
public sealed record ReconciliationOverviewResponse(
    long OpenDiscrepancies,
    long FailedDays,
    DateTimeOffset? LastCompletedAt);
