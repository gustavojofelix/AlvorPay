using AlvorPay.Modules.Merchants.Contracts;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Admin;

public sealed record MonitoredDelivery(MerchantSummary Merchant, WebhookDeliveryResponse Delivery);
