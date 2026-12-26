using System.Security.Claims;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Members;

internal static class ActingMember
{
    /// <summary>The role of the person who sent the request, as the access check found it.</summary>
    public static MerchantRole GetMerchantRole(this ClaimsPrincipal user) =>
        Enum.Parse<MerchantRole>(user.FindFirstValue(PortalClaims.MerchantRole)!, ignoreCase: true);
}
