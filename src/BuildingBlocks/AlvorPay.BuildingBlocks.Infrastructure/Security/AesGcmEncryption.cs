using System.Security.Cryptography;

namespace AlvorPay.BuildingBlocks.Infrastructure.Security;

/// <summary>
/// AES-256-GCM with keys from configuration. The result is the nonce, the tag and the encrypted bytes.
/// The associated data ties a value to its row, so it cannot be copied to another one.
/// </summary>
public static class AesGcmEncryption
{
    private const int KeySize = 32;
    private const int NonceSize = 12;
    private const int TagSize = 16;

    public static string GenerateKey() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(KeySize));

    public static byte[] Encrypt(byte[] key, ReadOnlySpan<byte> value, ReadOnlySpan<byte> associatedData)
    {
        byte[] result = new byte[NonceSize + TagSize + value.Length];
        Span<byte> nonce = result.AsSpan(0, NonceSize);
        RandomNumberGenerator.Fill(nonce);
        using AesGcm aes = new(key, TagSize);
        aes.Encrypt(
            nonce, value, result.AsSpan(NonceSize + TagSize), result.AsSpan(NonceSize, TagSize), associatedData);
        return result;
    }

    public static byte[] Decrypt(byte[] key, ReadOnlySpan<byte> encrypted, ReadOnlySpan<byte> associatedData)
    {
        byte[] value = new byte[encrypted.Length - NonceSize - TagSize];
        using AesGcm aes = new(key, TagSize);
        aes.Decrypt(
            encrypted[..NonceSize],
            encrypted[(NonceSize + TagSize)..],
            encrypted.Slice(NonceSize, TagSize),
            value,
            associatedData);
        return value;
    }

    /// <exception cref="InvalidOperationException">The key is missing or is not 256 bits.</exception>
    public static byte[] GetKey(IReadOnlyDictionary<string, string> keys, string keyId, string sectionName)
    {
        ArgumentNullException.ThrowIfNull(keys);
        byte[] key = new byte[KeySize];
        return keys.TryGetValue(keyId, out string? text)
            && Convert.TryFromBase64String(text, key, out int length)
            && length == KeySize
            ? key
            : throw new InvalidOperationException(
                $"{sectionName}:EncryptionKeys needs a 256-bit Base64 key with the ID '{keyId}'. "
                + "Create one with 'AlvorPay.Admin generate-encryption-key'.");
    }
}
