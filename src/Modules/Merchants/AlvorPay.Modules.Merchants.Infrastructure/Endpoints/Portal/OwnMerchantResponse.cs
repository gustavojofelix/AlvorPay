namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed record OwnMerchantResponse(Guid Id, string Name, string Status, string Role);
