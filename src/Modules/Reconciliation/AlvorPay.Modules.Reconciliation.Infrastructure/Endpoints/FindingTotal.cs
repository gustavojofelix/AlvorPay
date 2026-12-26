namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

/// <param name="Kind"><c>COLLECTION</c> or <c>REFUND</c>.</param>
/// <param name="Finding">Such as <c>MATCHED</c> or <c>AMOUNT_MISMATCH</c>.</param>
/// <param name="Currency">Totals never mix currencies.</param>
/// <param name="Count">How many items.</param>
/// <param name="Open">How many still need an explanation.</param>
/// <param name="ExpectedMinorUnits">The sum according to AlvorPay.</param>
/// <param name="ReportedMinorUnits">The sum according to the provider.</param>
public sealed record FindingTotal(
    string Kind,
    string Finding,
    string Currency,
    int Count,
    int Open,
    long ExpectedMinorUnits,
    long ReportedMinorUnits);
