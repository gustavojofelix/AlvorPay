using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.Modules.Merchants.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;

namespace AlvorPay.Api.Authentication;

/// <summary>Authenticates <c>Authorization: Bearer {API key}</c>. Never logs the key.</summary>
internal sealed class ApiKeyAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IApplicationAuthenticator authenticator)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "ApiKey";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (Request.Headers.Authorization.Count == 0)
        {
            return AuthenticateResult.NoResult();
        }

        if (!AuthenticationHeaderValue.TryParse(Request.Headers.Authorization, out AuthenticationHeaderValue? header)
            || !string.Equals(header.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrEmpty(header.Parameter))
        {
            return AuthenticateResult.Fail("The authorization header is not valid.");
        }

        AuthenticatedApplication? application =
            await authenticator.AuthenticateAsync(header.Parameter, Context.RequestAborted);
        if (application is null)
        {
            return AuthenticateResult.Fail("The API key is not valid.");
        }

        ClaimsIdentity identity = new(
            [
                new Claim(ApplicationClaims.MerchantId, application.MerchantId.ToString()),
                new Claim(ApplicationClaims.ApplicationId, application.ApplicationId.ToString()),
                new Claim(
                    ApplicationClaims.CanStartPaymentsClaim,
                    application.CanStartPayments ? "true" : "false",
                    ClaimValueTypes.Boolean),
            ],
            SchemeName);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers[HeaderNames.WWWAuthenticate] = "Bearer";
        return base.HandleChallengeAsync(properties);
    }
}
