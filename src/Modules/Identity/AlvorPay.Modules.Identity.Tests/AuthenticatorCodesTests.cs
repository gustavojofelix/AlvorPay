using System.Text;
using AlvorPay.BuildingBlocks.Infrastructure.Security;
using AlvorPay.Modules.Identity.Application;
using AlvorPay.Modules.Identity.Domain;
using AlvorPay.Modules.Identity.Infrastructure.SignIn;
using Xunit;

namespace AlvorPay.Modules.Identity.Tests;

public sealed class AuthenticatorCodesTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 8, 0, 0, TimeSpan.Zero);

    // The SHA-1 rows of RFC 6238, appendix B, shortened to the last six digits.
    [Theory]
    [InlineData(59, "287082")]
    [InlineData(1111111109, "081804")]
    [InlineData(1111111111, "050471")]
    [InlineData(1234567890, "005924")]
    [InlineData(2000000000, "279037")]
    [InlineData(20000000000, "353130")]
    public void Codes_match_the_standard(long unixTime, string expected) => Assert.Equal(
        expected,
        AuthenticatorCodes.Compute(Encoding.ASCII.GetBytes("12345678901234567890"), unixTime / 30));

    // RFC 4648, section 10, without padding.
    [Theory]
    [InlineData("f", "MY")]
    [InlineData("fo", "MZXQ")]
    [InlineData("foo", "MZXW6")]
    [InlineData("foobar", "MZXW6YTBOI")]
    public void Keys_are_written_in_base32(string text, string expected) =>
        Assert.Equal(expected, AuthenticatorCodes.ToBase32(Encoding.ASCII.GetBytes(text)));

    [Fact]
    public void A_code_works_once_and_only_near_its_time()
    {
        AuthenticatorCodes codes = new(CreateOptions());
        User user = User.Invite("Ana", "ana@example.com", null, Now);
        byte[] secret = FromBase32(codes.Prepare(user, Now));
        long step = Now.ToUnixTimeSeconds() / 30;

        Assert.False(codes.Accept(user, AuthenticatorCodes.Compute(secret, step - 2), Now));
        Assert.False(codes.Accept(user, AuthenticatorCodes.Compute(secret, step + 2), Now));
        Assert.True(codes.Accept(user, AuthenticatorCodes.Compute(secret, step), Now));
        Assert.False(codes.Accept(user, AuthenticatorCodes.Compute(secret, step), Now));
        Assert.False(codes.Accept(user, AuthenticatorCodes.Compute(secret, step - 1), Now));
        Assert.True(codes.Accept(user, AuthenticatorCodes.Compute(secret, step + 1), Now));
    }

    [Fact]
    public void The_stored_key_is_encrypted_and_belongs_to_one_user()
    {
        AuthenticatorCodes codes = new(CreateOptions());
        User ana = User.Invite("Ana", "ana@example.com", null, Now);
        User rui = User.Invite("Rui", "rui@example.com", null, Now);
        byte[] secret = FromBase32(codes.Prepare(ana, Now));

        Assert.Equal(-1, ana.EncryptedAuthenticatorKey.AsSpan().IndexOf(secret));
        rui.SetAuthenticatorKey(ana.EncryptedAuthenticatorKey!, Now);
        Assert.ThrowsAny<System.Security.Cryptography.CryptographicException>(
            () => codes.Accept(rui, "123456", Now));
    }

    private static IdentityOptions CreateOptions()
    {
        IdentityOptions options = new() { ActiveEncryptionKey = "test" };
        options.EncryptionKeys["test"] = AesGcmEncryption.GenerateKey();
        return options;
    }

    private static byte[] FromBase32(string text)
    {
        List<byte> bytes = [];
        int buffer = 0;
        int bits = 0;
        foreach (char letter in text)
        {
            buffer = ((buffer << 5) | "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567".IndexOf(letter, StringComparison.Ordinal)) & 0xFFFF;
            bits += 5;
            if (bits >= 8)
            {
                bits -= 8;
                bytes.Add((byte)(buffer >> bits));
            }
        }

        return [.. bytes];
    }
}
