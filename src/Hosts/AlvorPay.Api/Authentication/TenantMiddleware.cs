using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;

namespace AlvorPay.Api.Authentication;

/// <summary>
/// Limits the request to the authenticated merchant's data. The merchant never comes from the URL, body or
/// any other header. Without a merchant, the scope sees no merchant data at all.
/// </summary>
internal sealed class TenantMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context, TenantContext tenant)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            tenant.UseMerchant(context.User.GetMerchantId());
        }

        return next(context);
    }
}
