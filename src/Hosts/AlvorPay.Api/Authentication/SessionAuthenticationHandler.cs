using System.Security.Claims;
using System.Text.Encodings.Web;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.Modules.Identity.Contracts;
using AlvorPay.Modules.Identity.Infrastructure.SignIn;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace AlvorPay.Api.Authentication;

/// <summary>Authenticates the session cookie of the portal. The session is checked in the database each time.</summary>
internal sealed class SessionAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    ISessionAuthenticator authenticator)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "Session";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (SessionCookies.Read(Context) is not { Length: > 0 } token)
        {
            return AuthenticateResult.NoResult();
        }

        AuthenticatedUser? user = await authenticator.AuthenticateAsync(token, Context.RequestAborted);
        if (user is null)
        {
            return AuthenticateResult.Fail("The session has ended.");
        }

        ClaimsIdentity identity = new(
            [
                new Claim(PortalClaims.UserId, user.UserId.ToString()),
                new Claim(PortalClaims.SessionId, user.SessionId.ToString()),
            ],
            SchemeName);
        if (user.IsComplete)
        {
            identity.AddClaims(user.StaffPermissions.Select(name => new Claim(PortalClaims.Permission, name)));
        }
        else
        {
            identity.AddClaim(new Claim(PortalClaims.IncompleteSession, "true"));
        }

        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName));
    }
}
