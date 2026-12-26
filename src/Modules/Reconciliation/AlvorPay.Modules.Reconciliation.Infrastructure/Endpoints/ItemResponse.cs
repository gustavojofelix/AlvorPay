using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Domain;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

/// <param name="Finding">
/// <c>MATCHED</c>, <c>MISSING_AT_PROVIDER</c>, <c>UNEXPECTED</c>, <c>DUPLICATE</c>, <c>AMOUNT_MISMATCH</c>,
/// <c>STATUS_MISMATCH</c> or <c>REFERENCE_MISMATCH</c>.
/// </param>
/// <param name="ExpectedMinorUnits">What AlvorPay has.</param>
/// <param name="ReportedMinorUnits">What the provider says.</param>
public sealed record ItemResponse(
    Guid Id,
    Guid BatchId,
    string Kind,
    string Finding,
    string Reference,
    Guid? MerchantId,
    Guid? PaymentId,
    Guid? RefundId,
    long? ExpectedMinorUnits,
    string? ExpectedCurrency,
    string? ExpectedStatus,
    long? ReportedMinorUnits,
    string? ReportedCurrency,
    bool IsOpen,
    DateTimeOffset? ResolvedAt,
    string? ResolvedBy,
    string? Resolution)
{
    public static ItemResponse From(ReconciliationItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return new ItemResponse(
            item.Id,
            item.BatchId,
            item.Kind.ToText(),
            item.Finding.ToText(),
            item.Reference,
            item.MerchantId,
            item.PaymentId,
            item.RefundId,
            item.ExpectedMinorUnits,
            item.ExpectedCurrency,
            item.ExpectedStatus,
            item.ReportedMinorUnits,
            item.ReportedCurrency,
            item.IsOpen,
            item.ResolvedAt,
            item.ResolvedBy,
            item.Resolution);
    }
}
