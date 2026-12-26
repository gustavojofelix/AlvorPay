namespace AlvorPay.Modules.Identity.Contracts;

public interface ISessionAuthenticator
{
    /// <summary>Finds the person behind a session token. Checked on every request, so it is never cached.</summary>
    /// <returns>Null when the session is unknown, ended or expired, or the user is disabled.</returns>
    Task<AuthenticatedUser?> AuthenticateAsync(string sessionToken, CancellationToken cancellationToken);
}
