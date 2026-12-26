namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

/// <param name="ContainsSimulatedMoney">Some of the money never existed.</param>
/// <param name="Batches">The latest completed comparison of each day and provider.</param>
/// <param name="Totals">The sums over those batches.</param>
public sealed record ReconciliationReportResponse(
    bool ContainsSimulatedMoney,
    IReadOnlyList<BatchResponse> Batches,
    IReadOnlyList<FindingTotal> Totals);
