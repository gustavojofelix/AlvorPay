using System.Security.Cryptography;
using System.Text;

namespace AlvorPay.Modules.Identity.Application;

/// <summary>Random tokens for sessions and links. Only their hash is stored.</summary>
public static class SecureToken
{
    private const int Bytes = 32;

    public static string Generate() => RandomNumberGenerator.GetHexString(Bytes * 2, lowercase: true);

    // A random 256-bit value cannot be guessed, so a fast hash is enough. See ADR-010.
    public static byte[] Hash(string token) => SHA256.HashData(Encoding.UTF8.GetBytes(token));
}
