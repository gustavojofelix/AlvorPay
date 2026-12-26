using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Application.Credentials;

/// <summary>Checks a key against the store. Nothing is cached, so a revoked key stops working at once.</summary>
public sealed class ApplicationAuthenticator(IMerchantStore store, CredentialEnvironment acceptedEnvironment, TimeProvider timeProvider)
    : IApplicationAuthenticator
{
    public async Task<AuthenticatedApplication?> AuthenticateAsync(
        string apiKey,
        CancellationToken cancellationToken)
    {
        ApiKey? key = ApiKey.Parse(apiKey);
        if (key is null || key.Environment != acceptedEnvironment)
        {
            return null;
        }

        CredentialLookup? found = await store.FindCredentialAsync(key.KeyId, cancellationToken);
        if (found is null
            || !key.Matches(found.Credential.SecretHash)
            || !found.Credential.IsActive
            || !found.IsApplicationActive
            || found.Credential.Environment != acceptedEnvironment)
        {
            return null;
        }

        await store.RecordUseAsync(found.Credential, timeProvider.GetUtcNow(), cancellationToken);
        return new AuthenticatedApplication(
            found.Credential.MerchantId,
            found.Credential.ApplicationId,
            found.Credential.Scopes);
    }
}
