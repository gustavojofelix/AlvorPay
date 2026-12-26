using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Application.Checkout;

/// <summary>A validated request to offer a payment to a customer.</summary>
/// <param name="Methods">The methods to offer. Empty offers every method that the application may use.</param>
public sealed record CreateCheckoutSession(
    Guid MerchantId,
    Guid ApplicationId,
    string IdempotencyKey,
    string MerchantReference,
    Money Amount,
    IReadOnlyList<string> Methods,
    PaymentDetails Details,
    TimeSpan? Lifetime);
