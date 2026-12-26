namespace AlvorPay.Modules.Merchants.Contracts;

/// <param name="Id">The merchant.</param>
/// <param name="Name">The name that people know it by.</param>
/// <param name="Status"><c>ACTIVE</c> or <c>SUSPENDED</c>.</param>
public sealed record MerchantSummary(Guid Id, string Name, string Status);
