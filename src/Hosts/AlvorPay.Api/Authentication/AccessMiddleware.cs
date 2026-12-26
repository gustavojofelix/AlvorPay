using System.Security.Claims;
using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Contracts;
using AlvorPay.Modules.Identity.Infrastructure.SignIn;
using Microsoft.AspNetCore.Authorization;

namespace AlvorPay.Api.Authentication;

/// <summary>
/// Decides whose data the request may touch. An API key belongs to one merchant. A person may choose a
/// merchant in the path, but only one they belong to. Without a decision, the scope sees no merchant data.
/// </summary>
internal sealed class AccessMiddleware(RequestDelegate next, IMerchantAccess merchants)
{
    private static readonly Error ForgeryTokenInvalid = new(
        "FORGERY_TOKEN_INVALID",
        $"Send the value of the {SessionCookies.ForgeryName} cookie in the {SessionCookies.ForgeryHeader} header.",
        ErrorType.Forbidden);

    private static readonly Error SecondFactorRequired = new(
        "SECOND_FACTOR_REQUIRED", "Confirm the second factor first.", ErrorType.Unauthenticated);

    private static readonly Error StaffOnly =
        new("FORBIDDEN", "You are not allowed to do this.", ErrorType.Forbidden);

    // The same for a merchant that does not exist, so that nobody can test which IDs are in use.
    private static readonly Error MerchantNotFound =
        new("MERCHANT_NOT_FOUND", "The merchant does not exist.", ErrorType.NotFound);

    public async Task InvokeAsync(HttpContext context, TenantContext tenant)
    {
        Error? refusal = ApiAreas.IsForPeople(context.Request.Path)
            ? await AdmitPersonAsync(context, tenant)
            : AdmitApplication(context, tenant);
        if (refusal is null)
        {
            await next(context);
            return;
        }

        await refusal.ToHttpResult().ExecuteAsync(context);
    }

    private static Error? AdmitApplication(HttpContext context, TenantContext tenant)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            tenant.UseMerchant(context.User.GetMerchantId());
        }

        return null;
    }

    private async Task<Error?> AdmitPersonAsync(HttpContext context, TenantContext tenant)
    {
        PathString path = context.Request.Path;
        EndpointMetadataCollection? metadata = context.GetEndpoint()?.Metadata;
        bool isSignedIn = context.User.Identity?.IsAuthenticated == true;
        if (isSignedIn && metadata?.GetMetadata<IAllowAnonymous>() is null)
        {
            if (!IsSafe(context.Request.Method) && !SessionCookies.HasValidForgeryToken(context))
            {
                return ForgeryTokenInvalid;
            }

            if (context.User.HasClaim(PortalClaims.IncompleteSession, "true")
                && metadata?.GetMetadata<AllowIncompleteSessionAttribute>() is null)
            {
                return SecondFactorRequired;
            }
        }

        if (ApiAreas.IsAccount(path))
        {
            tenant.UsePlatform("Sign-in and account");
            return null;
        }

        // Authorization answers 401 for these.
        if (!isSignedIn)
        {
            return null;
        }

        if (ApiAreas.IsAdmin(path))
        {
            if (!context.User.IsStaff())
            {
                return StaffOnly;
            }

            tenant.UsePlatform("Alvor staff");
            return null;
        }

        return await AdmitMemberAsync(context, tenant);
    }

    private async Task<Error?> AdmitMemberAsync(HttpContext context, TenantContext tenant)
    {
        if (!context.Request.RouteValues.TryGetValue("merchantId", out object? value))
        {
            return null;
        }

        MerchantMembership? membership = Guid.TryParse(value?.ToString(), out Guid merchantId)
            ? await merchants.FindAsync(context.User.GetUserId(), merchantId, context.RequestAborted)
            : null;
        if (membership is null)
        {
            return MerchantNotFound;
        }

        tenant.UseMerchant(membership.MerchantId);

        // Staff permissions do not apply in the portal, so the identity is replaced and not extended.
        ClaimsIdentity identity = new(
            context.User.Claims.Where(claim => claim.Type != PortalClaims.Permission),
            SessionAuthenticationHandler.SchemeName);
        identity.AddClaim(new Claim(PortalClaims.MerchantRole, membership.Role));
        identity.AddClaims(membership.Permissions.Select(name => new Claim(PortalClaims.Permission, name)));
        context.User = new ClaimsPrincipal(identity);
        return null;
    }

    private static bool IsSafe(string method) =>
        HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method);
}
