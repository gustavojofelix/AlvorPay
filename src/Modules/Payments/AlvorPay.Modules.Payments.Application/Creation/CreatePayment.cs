using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Application.Creation;

/// <summary>A validated request to collect a payment.</summary>
/// <param name="CanStartPayments">False when the merchant is suspended.</param>
public sealed record CreatePayment(
    Guid MerchantId,
    Guid ApplicationId,
    bool CanStartPayments,
    string IdempotencyKey,
    string MerchantReference,
    Money Amount,
    PaymentMethod Method,
    string CustomerPhoneNumber,
    string? TraceId)
{
    /// <summary>Leaves out the phone number, in case the request is logged by mistake.</summary>
    public override string ToString() => $"Create payment {MerchantReference}";
}
