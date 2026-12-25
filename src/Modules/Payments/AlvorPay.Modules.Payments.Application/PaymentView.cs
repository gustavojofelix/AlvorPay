using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Application;

/// <summary>A payment as merchants see it.</summary>
/// <param name="Amount">In minor units: 15000 means 150.00 MZN.</param>
/// <param name="CustomerPhoneNumber">Masked, except for the last three digits.</param>
public sealed record PaymentView(
    Guid Id,
    string MerchantReference,
    long Amount,
    string Currency,
    string Method,
    string Status,
    string? FailureReason,
    string? ProviderReference,
    string CustomerPhoneNumber,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public static PaymentView From(Payment payment)
    {
        ArgumentNullException.ThrowIfNull(payment);
        return new PaymentView(
            payment.Id,
            payment.MerchantReference,
            payment.AmountMinorUnits,
            payment.CurrencyCode,
            payment.Method.ToString().ToUpperInvariant(),
            payment.Status.ToString().ToUpperInvariant(),
            payment.FailureReason,
            payment.ProviderReference,
            Mask(payment.CustomerPhoneNumber),
            payment.CreatedAt,
            payment.UpdatedAt);
    }

    private static string Mask(string phoneNumber) =>
        new string('*', Math.Max(phoneNumber.Length - 3, 0)) + phoneNumber[Math.Max(phoneNumber.Length - 3, 0)..];
}
