namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

/// <param name="ActiveSubscriptions">Subscriptions that nobody has cancelled.</param>
/// <param name="Drafts">Invoices that wait for a person to check and issue them.</param>
/// <param name="Unpaid">Issued invoices without confirmed money.</param>
/// <param name="Overdue">Those whose due date is over.</param>
/// <param name="UnpaidMinorUnits">What the unpaid ones add up to, tax included.</param>
public sealed record BillingOverviewResponse(
    long ActiveSubscriptions,
    long Drafts,
    long Unpaid,
    long Overdue,
    long UnpaidMinorUnits,
    string Currency);
