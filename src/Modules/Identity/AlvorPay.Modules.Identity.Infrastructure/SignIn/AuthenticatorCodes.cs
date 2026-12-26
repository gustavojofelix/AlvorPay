using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using AlvorPay.BuildingBlocks.Infrastructure.Security;
using AlvorPay.Modules.Identity.Application;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Infrastructure.SignIn;

/// <summary>
/// Time-based one-time passwords (RFC 6238). ASP.NET Core Identity has them too, but it stores the keys as
/// plain text and accepts a code more than once (ADR-016).
/// </summary>
internal sealed class AuthenticatorCodes(IdentityOptions options) : IAuthenticatorCodes
{
    private const int KeyBytes = 20;
    private const int SecondsPerStep = 30;
    private const int Digits = 6;
    private const int Modulus = 1_000_000;
    private const string Base32 = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

    public static void Validate(IdentityOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        foreach (string keyId in options.EncryptionKeys.Keys.Append(options.ActiveEncryptionKey))
        {
            GetKey(options, keyId);
        }
    }

    public string Prepare(User user, DateTimeOffset now)
    {
        byte[] secret = RandomNumberGenerator.GetBytes(KeyBytes);
        byte[] encrypted = AesGcmEncryption.Encrypt(
            GetKey(options, options.ActiveEncryptionKey), secret, user.Id.ToByteArray());

        // The ID of the encryption key comes first, so that old values stay readable after a new key.
        byte[] keyId = Encoding.UTF8.GetBytes(options.ActiveEncryptionKey);
        user.SetAuthenticatorKey([(byte)keyId.Length, .. keyId, .. encrypted], now);
        return ToBase32(secret);
    }

    public bool Accept(User user, string code, DateTimeOffset now)
    {
        if (user.EncryptedAuthenticatorKey is not { } stored || code.Length != Digits)
        {
            return false;
        }

        byte[] secret = Decrypt(stored, user.Id);
        long current = now.ToUnixTimeSeconds() / SecondsPerStep;

        // A phone's clock may be up to one step wrong in either direction.
        for (long step = current - 1; step <= current + 1; step++)
        {
            if (CryptographicOperations.FixedTimeEquals(
                Encoding.ASCII.GetBytes(Compute(secret, step)), Encoding.UTF8.GetBytes(code)))
            {
                return user.AcceptAuthenticatorStep(step);
            }
        }

        return false;
    }

    internal static string Compute(byte[] secret, long step)
    {
        Span<byte> counter = stackalloc byte[sizeof(long)];
        BinaryPrimitives.WriteInt64BigEndian(counter, step);
#pragma warning disable CA5350 // Authenticator apps support only HMAC-SHA1, which is still safe for this use.
        byte[] hash = HMACSHA1.HashData(secret, counter);
#pragma warning restore CA5350
        int offset = hash[^1] & 0x0F;
        int number = BinaryPrimitives.ReadInt32BigEndian(hash.AsSpan(offset)) & int.MaxValue;
        return (number % Modulus).ToString("D6", CultureInfo.InvariantCulture);
    }

    internal static string ToBase32(ReadOnlySpan<byte> bytes)
    {
        StringBuilder text = new();
        int buffer = 0;
        int bits = 0;
        foreach (byte value in bytes)
        {
            buffer = (buffer << 8) | value;
            bits += 8;
            while (bits >= 5)
            {
                bits -= 5;
                text.Append(Base32[(buffer >> bits) & 31]);
            }

            buffer &= (1 << bits) - 1;
        }

        if (bits > 0)
        {
            text.Append(Base32[(buffer << (5 - bits)) & 31]);
        }

        return text.ToString();
    }

    private static byte[] GetKey(IdentityOptions options, string keyId) =>
        AesGcmEncryption.GetKey(options.EncryptionKeys, keyId, IdentityOptions.SectionName);

    private byte[] Decrypt(ReadOnlySpan<byte> stored, Guid userId)
    {
        int length = stored[0];
        string keyId = Encoding.UTF8.GetString(stored.Slice(1, length));
        return AesGcmEncryption.Decrypt(GetKey(options, keyId), stored[(1 + length)..], userId.ToByteArray());
    }
}
