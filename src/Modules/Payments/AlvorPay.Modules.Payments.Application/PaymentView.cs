using System.Text.Json;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Application;

/// <summary>A payment as merchants see it.</summary>
/// <param name="Amount">In minor units: 15000 means 150.00 MZN.</param>
/// <param name="CustomerPhoneNumber">Masked, except for the last three digits.</param>
/// <param name="ExpiresAt">Without a submission by then, the payment expires.</param>
/// <param name="SettlementStatus"><c>NOT_DUE</c>, <c>AWAITING</c> or <c>SETTLED</c>.</param>
/// <param name="RefundedAmount">What succeeded refunds have given back, in minor units.</param>
/// <param name="CancelRequestedAt">When someone asked to stop it. The provider's answer decides.</param>
public record PaymentView(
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
    DateTimeOffset UpdatedAt,
    string? Description = null,
    string? CustomerName = null,
    string? CustomerEmail = null,
    string? ReturnUrl = null,
    string? CancelUrl = null,
    JsonElement? Metadata = null,
    DateTimeOffset? ExpiresAt = null,
    string SettlementStatus = "NOT_DUE",
    long RefundedAmount = 0,
    DateTimeOffset? CancelRequestedAt = null,
    Guid? CheckoutSessionId = null)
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
            payment.UpdatedAt,
            payment.Details.Description,
            payment.Details.CustomerName,
            payment.Details.CustomerEmail,
            payment.Details.ReturnUrl,
            payment.Details.CancelUrl,
            ReadMetadata(payment.Details.Metadata),
            payment.ExpiresAt,
            payment.Settlement switch
            {
                Domain.SettlementStatus.Awaiting => "AWAITING",
                Domain.SettlementStatus.Settled => "SETTLED",
                _ => "NOT_DUE",
            },
            payment.RefundedMinorUnits,
            payment.CancelRequestedAt,
            payment.CheckoutSessionId);
    }

    internal static JsonElement? ReadMetadata(string? json) =>
        json is null ? null : JsonSerializer.Deserialize<JsonElement>(json);

    private static string Mask(string phoneNumber) =>
        new string('*', Math.Max(phoneNumber.Length - 3, 0)) + phoneNumber[Math.Max(phoneNumber.Length - 3, 0)..];
}
