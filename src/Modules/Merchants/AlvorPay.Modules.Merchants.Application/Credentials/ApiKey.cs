using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Application.Credentials;

/// <summary>
/// An API key in the form <c>alvp_{sandbox|live}_{key ID}_{secret}</c> (ADR-010). The prefix lets secret
/// scanners recognise a leaked key.
/// </summary>
public sealed partial class ApiKey
{
    private const int KeyIdBytes = 8;
    private const int SecretBytes = 32;

    private readonly string _secret;

    private ApiKey(CredentialEnvironment environment, string keyId, string secret)
    {
        Environment = environment;
        KeyId = keyId;
        _secret = secret;
    }

    public CredentialEnvironment Environment { get; }

    public string KeyId { get; }

    public static ApiKey Generate(CredentialEnvironment environment) => new(
        environment,
        RandomNumberGenerator.GetHexString(KeyIdBytes * 2, lowercase: true),
        RandomNumberGenerator.GetHexString(SecretBytes * 2, lowercase: true));

    /// <returns>Null when the text is not a well-formed key, which avoids a database query.</returns>
    public static ApiKey? Parse(string? text)
    {
        Match match = Format().Match(text ?? string.Empty);
        return match.Success
            ? new ApiKey(
                match.Groups["environment"].Value == "live"
                    ? CredentialEnvironment.Live
                    : CredentialEnvironment.Sandbox,
                match.Groups["id"].Value,
                match.Groups["secret"].Value)
            : null;
    }

    /// <summary>
    /// Hashes the secret with SHA-256. A slow password hash is unnecessary, because 256 random bits
    /// cannot be guessed, and it would add delay to every request.
    /// </summary>
    public byte[] HashSecret() => SHA256.HashData(Encoding.ASCII.GetBytes(_secret));

    /// <summary>Compares in constant time.</summary>
    public bool Matches(byte[] secretHash) => CryptographicOperations.FixedTimeEquals(HashSecret(), secretHash);

    /// <summary>Returns the full key, including the secret. Show it once and never log it.</summary>
    public string Reveal() =>
        $"alvp_{(Environment == CredentialEnvironment.Live ? "live" : "sandbox")}_{KeyId}_{_secret}";

    /// <summary>Omits the secret, so a key that is logged by mistake does not leak.</summary>
    public override string ToString() => $"API key {KeyId}";

    [GeneratedRegex(@"\Aalvp_(?<environment>sandbox|live)_(?<id>[0-9a-f]{16})_(?<secret>[0-9a-f]{64})\z")]
    private static partial Regex Format();
}
