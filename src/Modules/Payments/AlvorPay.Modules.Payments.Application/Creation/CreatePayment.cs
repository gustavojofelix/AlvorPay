using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Application.Creation;

/// <summary>A validated request to collect a payment.</summary>
public sealed record CreatePayment(
    Guid MerchantId,
    Guid ApplicationId,
    string IdempotencyKey,
    string MerchantReference,
    Money Amount,
    PaymentMethod Method,
    string CustomerPhoneNumber,
    string? TraceId)
{
    public PaymentDetails Details { get; init; } = new();

    /// <summary>How long the payment may wait to be submitted. The configured time, if left out.</summary>
    public TimeSpan? TimeToSubmit { get; init; }

    /// <summary>Leaves out the phone number, in case the request is logged by mistake.</summary>
    public override string ToString() => $"Create payment {MerchantReference}";
}
