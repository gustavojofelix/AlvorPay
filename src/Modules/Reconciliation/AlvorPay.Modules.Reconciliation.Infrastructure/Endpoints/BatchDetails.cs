namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed record BatchDetails(BatchResponse Batch, IReadOnlyList<FindingTotal> Totals);
