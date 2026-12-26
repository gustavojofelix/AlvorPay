using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Billing.Domain;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints;

/// <param name="Number">Null until it is issued.</param>
/// <param name="Status"><c>DRAFT</c>, <c>ISSUED</c>, <c>PAID</c> or <c>VOID</c>.</param>
/// <param name="PeriodEnd">The first day after the period.</param>
public sealed record InvoiceResponse(
    Guid Id,
    string? Number,
    string Status,
    Guid? SubscriptionId,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    DateOnly? DueOn,
    string Currency,
    long NetMinorUnits,
    long TaxMinorUnits,
    long TotalMinorUnits,
    DateTimeOffset CreatedAt,
    DateTimeOffset? IssuedAt)
{
    public static InvoiceResponse From(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return new InvoiceResponse(
            invoice.Id,
            invoice.Number,
            invoice.Status.ToText(),
            invoice.SubscriptionId,
            invoice.PeriodStart,
            invoice.PeriodEnd,
            invoice.DueOn,
            invoice.CurrencyCode,
            invoice.NetMinorUnits,
            invoice.TaxMinorUnits,
            invoice.TotalMinorUnits,
            invoice.CreatedAt,
            invoice.IssuedAt);
    }
}
