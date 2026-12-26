namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class InvoiceNoteRequest
{
    public Guid Id { get; set; }

    /// <summary>The reference of the money, or why the invoice is cancelled.</summary>
    public string? Note { get; set; }
}
