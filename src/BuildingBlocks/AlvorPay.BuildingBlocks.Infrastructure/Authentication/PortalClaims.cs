using System.Security.Claims;
using AlvorPay.BuildingBlocks.Contracts.Access;

namespace AlvorPay.BuildingBlocks.Infrastructure.Authentication;

/// <summary>Claims that describe the person behind a portal request.</summary>
public static class PortalClaims
{
    public const string UserId = "alvorpay:user_id";
    public const string SessionId = "alvorpay:session_id";
    public const string MerchantRole = "alvorpay:merchant_role";

    /// <summary>Present until the second factor is confirmed.</summary>
    public const string IncompleteSession = "alvorpay:incomplete_session";

    /// <summary>The claim that FastEndpoints checks for <c>Permissions(…)</c>.</summary>
    public const string Permission = "permissions";

    public static Guid GetUserId(this ClaimsPrincipal user) => GetId(user, UserId);

    public static Guid GetSessionId(this ClaimsPrincipal user) => GetId(user, SessionId);

    public static bool IsPerson(this ClaimsPrincipal user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return user.HasClaim(claim => claim.Type == UserId);
    }

    public static bool IsStaff(this ClaimsPrincipal user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return user.HasClaim(claim => claim.Type == Permission
            && claim.Value.StartsWith(PlatformPermissions.Prefix, StringComparison.Ordinal));
    }

    private static Guid GetId(ClaimsPrincipal user, string type)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Guid.TryParse(user.FindFirstValue(type), out Guid id)
            ? id
            : throw new InvalidOperationException($"The request has no {type} claim.");
    }
}
