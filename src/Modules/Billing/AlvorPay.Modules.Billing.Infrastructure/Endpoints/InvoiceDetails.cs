using AlvorPay.Modules.Billing.Domain;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints;

public sealed record InvoiceDetails(InvoiceResponse Invoice, IReadOnlyList<InvoiceLineResponse> Lines)
{
    public static InvoiceDetails From(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return new InvoiceDetails(
            InvoiceResponse.From(invoice),
            [
                .. invoice.Lines.OrderBy(line => line.Position).Select(line => new InvoiceLineResponse(
                    line.Description,
                    line.Quantity,
                    line.UnitPriceMinorUnits,
                    line.NetMinorUnits,
                    line.TaxMinorUnits)),
            ]);
    }
}
