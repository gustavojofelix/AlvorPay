using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Identity.Infrastructure.SignIn;

/// <summary>
/// The session cookie, which scripts cannot read, and the token against cross-site request forgery, which
/// Angular copies from its cookie into a header.
/// </summary>
public static class SessionCookies
{
    /// <summary>The prefix makes browsers insist on HTTPS, this exact host and the root path.</summary>
    public const string SessionName = "__Host-alvorpay-session";

    public const string ForgeryName = "XSRF-TOKEN";
    public const string ForgeryHeader = "X-XSRF-TOKEN";

    public static void Write(HttpContext context, string sessionToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Response.Cookies.Append(SessionName, sessionToken, Options(httpOnly: true));
        context.Response.Cookies.Append(ForgeryName, GetForgeryToken(sessionToken), Options(httpOnly: false));
    }

    public static void Clear(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Response.Cookies.Delete(SessionName, Options(httpOnly: true));
        context.Response.Cookies.Delete(ForgeryName, Options(httpOnly: false));
    }

    public static string? Read(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return context.Request.Cookies[SessionName];
    }

    /// <summary>Another site can make a browser send the cookie, but it cannot read or guess this header.</summary>
    public static bool HasValidForgeryToken(HttpContext context) =>
        Read(context) is { } token
        && CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(GetForgeryToken(token)),
            Encoding.UTF8.GetBytes(context.Request.Headers[ForgeryHeader].ToString()));

    // Derived from the session, so there is nothing more to store and a token from another session fails.
    private static string GetForgeryToken(string sessionToken) => Convert.ToHexStringLower(
        HMACSHA256.HashData(Encoding.UTF8.GetBytes(sessionToken), "cross-site request forgery"u8));

    private static CookieOptions Options(bool httpOnly) => new()
    {
        HttpOnly = httpOnly,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = "/",
    };
}
