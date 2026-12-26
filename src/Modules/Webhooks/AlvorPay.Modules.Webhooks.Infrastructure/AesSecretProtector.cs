using System.Text;
using AlvorPay.BuildingBlocks.Infrastructure.Security;
using AlvorPay.Modules.Webhooks.Application;

namespace AlvorPay.Modules.Webhooks.Infrastructure;

/// <summary>Encrypts webhook signing secrets. Each value is tied to the ID of its secret.</summary>
public sealed class AesSecretProtector(WebhookOptions options) : ISecretProtector
{
    public static string GenerateKey() => AesGcmEncryption.GenerateKey();

    /// <exception cref="InvalidOperationException">A key is missing or malformed.</exception>
    public static void Validate(WebhookOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        GetKey(options, options.ActiveEncryptionKey);
        foreach (string keyId in options.EncryptionKeys.Keys)
        {
            GetKey(options, keyId);
        }
    }

    public ProtectedSecret Protect(Guid secretId, string secret) => new(
        options.ActiveEncryptionKey,
        AesGcmEncryption.Encrypt(
            GetKey(options, options.ActiveEncryptionKey),
            Encoding.UTF8.GetBytes(secret),
            secretId.ToByteArray()));

    public string Unprotect(Guid secretId, ProtectedSecret secret)
    {
        ArgumentNullException.ThrowIfNull(secret);
        return Encoding.UTF8.GetString(AesGcmEncryption.Decrypt(
            GetKey(options, secret.EncryptionKeyId), secret.EncryptedValue, secretId.ToByteArray()));
    }

    private static byte[] GetKey(WebhookOptions options, string keyId) =>
        AesGcmEncryption.GetKey(options.EncryptionKeys, keyId, WebhookOptions.SectionName);
}
