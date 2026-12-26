using AlvorPay.Modules.Merchants.Contracts;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed record MerchantInvoice(MerchantSummary Merchant, InvoiceResponse Invoice);
