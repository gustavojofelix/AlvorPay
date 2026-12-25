namespace AlvorPay.Modules.Webhooks.Application;

/// <summary>Encrypts signing secrets for storage.</summary>
public interface ISecretProtector
{
    /// <param name="secretId">Bound to the result, so a stored value cannot be moved to another secret.</param>
    /// <param name="secret">The text to encrypt.</param>
    ProtectedSecret Protect(Guid secretId, string secret);

    /// <exception cref="InvalidOperationException">The encryption key is not configured.</exception>
    string Unprotect(Guid secretId, ProtectedSecret secret);
}
