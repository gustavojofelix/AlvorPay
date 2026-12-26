using AlvorPay.Modules.Merchants.Contracts;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed record MerchantSubscription(MerchantSummary Merchant, SubscriptionResponse Subscription);
