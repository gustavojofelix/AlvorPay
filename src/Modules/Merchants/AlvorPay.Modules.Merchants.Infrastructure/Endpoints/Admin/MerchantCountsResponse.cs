namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed record MerchantCountsResponse(int Active, int Suspended, int AwaitingVerification);
