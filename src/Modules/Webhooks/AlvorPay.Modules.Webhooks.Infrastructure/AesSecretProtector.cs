using System.Security.Cryptography;
using System.Text;
using AlvorPay.Modules.Webhooks.Application;

namespace AlvorPay.Modules.Webhooks.Infrastructure;

/// <summary>Encrypts with AES-256-GCM. The stored value is the nonce, the tag and the encrypted text.</summary>
public sealed class AesSecretProtector(WebhookOptions options) : ISecretProtector
{
    private const int KeySize = 32;
    private const int NonceSize = 12;
    private const int TagSize = 16;

    public static string GenerateKey() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(KeySize));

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

    public ProtectedSecret Protect(Guid secretId, string secret)
    {
        byte[] text = Encoding.UTF8.GetBytes(secret);
        byte[] result = new byte[NonceSize + TagSize + text.Length];
        Span<byte> nonce = result.AsSpan(0, NonceSize);
        RandomNumberGenerator.Fill(nonce);
        using AesGcm aes = new(GetKey(options, options.ActiveEncryptionKey), TagSize);
        aes.Encrypt(
            nonce,
            text,
            result.AsSpan(NonceSize + TagSize),
            result.AsSpan(NonceSize, TagSize),
            secretId.ToByteArray());
        return new ProtectedSecret(options.ActiveEncryptionKey, result);
    }

    public string Unprotect(Guid secretId, ProtectedSecret secret)
    {
        ArgumentNullException.ThrowIfNull(secret);
        ReadOnlySpan<byte> stored = secret.EncryptedValue;
        byte[] text = new byte[stored.Length - NonceSize - TagSize];
        using AesGcm aes = new(GetKey(options, secret.EncryptionKeyId), TagSize);
        aes.Decrypt(
            stored[..NonceSize],
            stored[(NonceSize + TagSize)..],
            stored.Slice(NonceSize, TagSize),
            text,
            secretId.ToByteArray());
        return Encoding.UTF8.GetString(text);
    }

    private static byte[] GetKey(WebhookOptions options, string keyId)
    {
        byte[] key = new byte[KeySize];
        return options.EncryptionKeys.TryGetValue(keyId, out string? text)
            && Convert.TryFromBase64String(text, key, out int length)
            && length == KeySize
            ? key
            : throw new InvalidOperationException(
                $"{WebhookOptions.SectionName}:{nameof(options.EncryptionKeys)} needs a 256-bit Base64 key with "
                + $"the ID '{keyId}'. Create one with 'AlvorPay.Admin generate-encryption-key'.");
    }
}
