using System.Security.Claims;

namespace AlvorPay.BuildingBlocks.Infrastructure.Authentication;

/// <summary>Claims that describe the application behind an API request.</summary>
public static class ApplicationClaims
{
    public const string MerchantId = "alvorpay:merchant_id";
    public const string ApplicationId = "alvorpay:application_id";
    public const string CanStartPayments = "alvorpay:can_start_payments";

    public static Guid GetMerchantId(this ClaimsPrincipal user) => GetId(user, MerchantId);

    public static Guid GetApplicationId(this ClaimsPrincipal user) => GetId(user, ApplicationId);

    private static Guid GetId(ClaimsPrincipal user, string type)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Guid.TryParse(user.FindFirstValue(type), out Guid id)
            ? id
            : throw new InvalidOperationException($"The request has no {type} claim.");
    }
}
