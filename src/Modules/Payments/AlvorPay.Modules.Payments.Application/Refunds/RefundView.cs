using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Application.Refunds;

/// <summary>A refund as merchants see it.</summary>
/// <param name="Id">The refund.</param>
/// <param name="PaymentId">The payment it belongs to.</param>
/// <param name="Amount">In minor units: 15000 means 150.00 MZN.</param>
/// <param name="Currency">The currency of the payment.</param>
/// <param name="Reason">Why the merchant gives the money back.</param>
/// <param name="Status"><c>PENDING</c>, <c>PROCESSING</c>, <c>SUCCEEDED</c> or <c>FAILED</c>.</param>
/// <param name="FailureReason">Why the provider refused.</param>
/// <param name="ProviderReference">The provider's own reference.</param>
/// <param name="CreatedAt">When it was requested.</param>
/// <param name="UpdatedAt">When its status last changed.</param>
public sealed record RefundView(
    Guid Id,
    Guid PaymentId,
    long Amount,
    string Currency,
    string Reason,
    string Status,
    string? FailureReason,
    string? ProviderReference,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public static RefundView From(Refund refund)
    {
        ArgumentNullException.ThrowIfNull(refund);
        return new RefundView(
            refund.Id,
            refund.PaymentId,
            refund.AmountMinorUnits,
            refund.CurrencyCode,
            refund.Reason,
            refund.Status.ToString().ToUpperInvariant(),
            refund.FailureReason,
            refund.ProviderReference,
            refund.CreatedAt,
            refund.UpdatedAt);
    }
}
