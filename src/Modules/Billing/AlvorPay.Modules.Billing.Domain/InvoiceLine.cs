using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Billing.Domain;

public sealed class InvoiceLine : IMerchantOwned
{
    public const int MaxDescriptionLength = 300;

    internal InvoiceLine(
        Guid id,
        Guid invoiceId,
        Guid merchantId,
        int position,
        string description,
        int quantity,
        long unitPriceMinorUnits,
        long taxMinorUnits)
    {
        Id = id;
        InvoiceId = invoiceId;
        MerchantId = merchantId;
        Position = position;
        Description = description;
        Quantity = quantity;
        UnitPriceMinorUnits = unitPriceMinorUnits;
        TaxMinorUnits = taxMinorUnits;
    }

    public Guid Id { get; }

    public Guid InvoiceId { get; }

    public Guid MerchantId { get; }

    public int Position { get; }

    public string Description { get; }

    public int Quantity { get; }

    public long UnitPriceMinorUnits { get; }

    /// <summary>The tax of the whole line.</summary>
    public long TaxMinorUnits { get; }

    public long NetMinorUnits => checked(Quantity * UnitPriceMinorUnits);
}
