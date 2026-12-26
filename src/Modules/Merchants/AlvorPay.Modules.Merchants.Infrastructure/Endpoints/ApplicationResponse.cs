namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints;

/// <param name="Id">The application.</param>
/// <param name="Merchant">Who owns it.</param>
/// <param name="Name">Its name.</param>
/// <param name="Description">What it is for.</param>
/// <param name="Status"><c>ACTIVE</c> or <c>DISABLED</c>.</param>
/// <param name="PaymentMethods">The only methods it may use. Empty means every method of the merchant.</param>
/// <param name="ActiveKeys">How many API keys work.</param>
/// <param name="CreatedAt">When it was registered.</param>
public sealed record ApplicationResponse(
    Guid Id,
    ApplicationMerchantResponse Merchant,
    string Name,
    string? Description,
    string Status,
    IReadOnlyList<string> PaymentMethods,
    int ActiveKeys,
    DateTimeOffset CreatedAt);
