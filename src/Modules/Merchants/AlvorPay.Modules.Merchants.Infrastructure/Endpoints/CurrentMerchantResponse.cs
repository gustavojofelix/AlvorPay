namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints;

/// <param name="PaymentMethods">The methods enabled for the merchant.</param>
public sealed record CurrentMerchantResponse(
    Guid Id,
    string Name,
    string Status,
    IReadOnlyList<string> PaymentMethods);
