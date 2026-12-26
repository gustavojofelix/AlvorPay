using System.Text.Json;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Application.Checkout;

/// <summary>A checkout session as the merchant's server sees it.</summary>
/// <param name="Id">Anyone who has it can read and pay the session.</param>
/// <param name="Url">Where to send the customer. Null when this deployment has no checkout address.</param>
/// <param name="Status"><c>OPEN</c>, <c>PAID</c> or <c>EXPIRED</c>.</param>
/// <param name="Amount">In minor units: 15000 means 150.00 MZN.</param>
public sealed record CheckoutSessionView(
    Guid Id,
    string? Url,
    string Status,
    string MerchantReference,
    long Amount,
    string Currency,
    string? Description,
    IReadOnlyList<string> Methods,
    string? ReturnUrl,
    string? CancelUrl,
    JsonElement? Metadata,
    Guid? PaymentId,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt)
{
    /// <param name="session">The session.</param>
    /// <param name="latest">Its latest payment, if any.</param>
    /// <param name="baseUrl">Where the checkout application is.</param>
    /// <param name="now">The current time.</param>
    public static CheckoutSessionView From(
        CheckoutSession session,
        Payment? latest,
        string baseUrl,
        DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(session);
        string status = latest?.Status == PaymentStatus.Succeeded
            ? "PAID"
            : session.IsExpired(now) && latest?.Status.IsFinal() != false ? "EXPIRED" : "OPEN";
        return new CheckoutSessionView(
            session.Id,
            string.IsNullOrEmpty(baseUrl) ? null : $"{baseUrl.TrimEnd('/')}/{session.Id}",
            status,
            session.MerchantReference,
            session.AmountMinorUnits,
            session.CurrencyCode,
            session.Details.Description,
            session.Methods,
            session.Details.ReturnUrl,
            session.Details.CancelUrl,
            PaymentView.ReadMetadata(session.Details.Metadata),
            latest?.Id,
            session.CreatedAt,
            session.ExpiresAt);
    }
}
