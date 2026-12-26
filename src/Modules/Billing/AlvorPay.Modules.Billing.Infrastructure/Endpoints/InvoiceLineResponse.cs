namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints;

/// <param name="NetMinorUnits">The quantity times the price.</param>
/// <param name="TaxMinorUnits">The tax of the whole line.</param>
public sealed record InvoiceLineResponse(
    string Description,
    int Quantity,
    long UnitPriceMinorUnits,
    long NetMinorUnits,
    long TaxMinorUnits);
