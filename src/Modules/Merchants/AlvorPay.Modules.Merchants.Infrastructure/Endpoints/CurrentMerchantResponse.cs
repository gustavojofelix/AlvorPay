namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints;

public sealed record CurrentMerchantResponse(Guid Id, string Name, string Status);
