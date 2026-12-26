namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class AddInvoiceLineRequest
{
    public Guid Id { get; set; }

    public string? Description { get; set; }

    public int Quantity { get; set; }

    public long? UnitPriceMinorUnits { get; set; }

    /// <summary>The tax of the whole line. Required, so that nobody forgets it.</summary>
    public long? TaxMinorUnits { get; set; }
}
