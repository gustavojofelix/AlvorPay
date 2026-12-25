namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints;

/// <summary>The application that the API key belongs to.</summary>
public sealed record CurrentApplicationResponse(Guid Id, string Name, CurrentMerchantResponse Merchant);
