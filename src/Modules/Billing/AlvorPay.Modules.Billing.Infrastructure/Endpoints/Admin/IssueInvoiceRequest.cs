namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class IssueInvoiceRequest
{
    public Guid Id { get; set; }

    /// <summary>The last day to pay, in Mozambican time.</summary>
    public DateOnly? DueOn { get; set; }
}
