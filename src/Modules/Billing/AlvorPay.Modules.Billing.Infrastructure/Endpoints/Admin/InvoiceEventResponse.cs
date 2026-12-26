namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

/// <param name="Status">What the invoice became.</param>
/// <param name="Note">The reference of the money, or why it was cancelled.</param>
public sealed record InvoiceEventResponse(string Status, string? Note, string Actor, DateTimeOffset OccurredAt);
