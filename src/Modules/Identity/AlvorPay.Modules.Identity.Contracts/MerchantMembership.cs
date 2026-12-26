namespace AlvorPay.Modules.Identity.Contracts;

/// <param name="MerchantId">The merchant.</param>
/// <param name="Role">The person's role there, such as <c>OWNER</c>.</param>
/// <param name="Permissions">What the role allows.</param>
public sealed record MerchantMembership(Guid MerchantId, string Role, IReadOnlyList<string> Permissions);
