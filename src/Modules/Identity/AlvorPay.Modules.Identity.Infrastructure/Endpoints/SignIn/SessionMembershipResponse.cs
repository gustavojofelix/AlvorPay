namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.SignIn;

public sealed record SessionMembershipResponse(Guid MerchantId, string Role, IReadOnlyList<string> Permissions);
