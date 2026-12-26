namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class DraftInvoiceRequest
{
    public Guid MerchantId { get; set; }

    public DateOnly? PeriodStart { get; set; }

    /// <summary>The first day after the period.</summary>
    public DateOnly? PeriodEnd { get; set; }
}
