namespace AlvorPay.Modules.Billing.Infrastructure.Persistence;

/// <summary>The last invoice number of a year. A row instead of a sequence, so a failure leaves no gap.</summary>
public sealed class InvoiceCounter
{
    public required int Year { get; init; }

    public required int LastNumber { get; init; }
}
