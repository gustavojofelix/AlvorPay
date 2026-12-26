using AlvorPay.Modules.Merchants.Contracts;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed record MerchantInvoiceDetails(
    MerchantSummary Merchant,
    InvoiceDetails Details,
    IReadOnlyList<InvoiceEventResponse> History);
