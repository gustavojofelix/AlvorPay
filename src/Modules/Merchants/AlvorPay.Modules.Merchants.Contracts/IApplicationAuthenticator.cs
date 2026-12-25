namespace AlvorPay.Modules.Merchants.Contracts;

public interface IApplicationAuthenticator
{
    /// <summary>
    /// Checks an API key. Returns null for any invalid key without saying why, since the reason would
    /// help an attacker.
    /// </summary>
    Task<AuthenticatedApplication?> AuthenticateAsync(string apiKey, CancellationToken cancellationToken);
}
