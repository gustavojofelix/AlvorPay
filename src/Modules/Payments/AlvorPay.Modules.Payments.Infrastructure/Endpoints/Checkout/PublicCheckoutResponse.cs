namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Checkout;

/// <summary>
/// What a customer may know about one order. Anyone with the address can read it, so it has nothing about
/// the customer.
/// </summary>
/// <param name="Methods">The methods that would work now.</param>
/// <param name="AcceptsPayment">Whether a new payment could start now.</param>
/// <param name="Payment">The latest payment, if any.</param>
public sealed record PublicCheckoutResponse(
    Guid Id,
    string MerchantName,
    string MerchantReference,
    string? Description,
    MoneyResponse Amount,
    IReadOnlyList<string> Methods,
    bool AcceptsPayment,
    string? ReturnUrl,
    string? CancelUrl,
    DateTimeOffset ExpiresAt,
    PublicPaymentResponse? Payment);
