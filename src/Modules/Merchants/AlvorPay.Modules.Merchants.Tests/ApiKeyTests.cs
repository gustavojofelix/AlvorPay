using AlvorPay.Modules.Merchants.Application.Credentials;
using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Tests;

public sealed class ApiKeyTests
{
    [Theory]
    [InlineData(CredentialEnvironment.Sandbox, "alvp_sandbox_")]
    [InlineData(CredentialEnvironment.Live, "alvp_live_")]
    public void A_generated_key_can_be_parsed_and_verified(CredentialEnvironment environment, string prefix)
    {
        ApiKey key = ApiKey.Generate(environment);

        ApiKey? parsed = ApiKey.Parse(key.Reveal());

        Assert.StartsWith(prefix, key.Reveal(), StringComparison.Ordinal);
        Assert.NotNull(parsed);
        Assert.Equal(environment, parsed.Environment);
        Assert.Equal(key.KeyId, parsed.KeyId);
        Assert.True(parsed.Matches(key.HashSecret()));
    }

    [Fact]
    public void Keys_are_unique_and_do_not_match_each_other()
    {
        ApiKey first = ApiKey.Generate(CredentialEnvironment.Sandbox);
        ApiKey second = ApiKey.Generate(CredentialEnvironment.Sandbox);

        Assert.NotEqual(first.KeyId, second.KeyId);
        Assert.False(first.Matches(second.HashSecret()));
    }

    [Fact]
    public void Text_and_hash_do_not_reveal_the_secret()
    {
        ApiKey key = ApiKey.Generate(CredentialEnvironment.Sandbox);
        string secret = key.Reveal().Split('_')[^1];

        Assert.DoesNotContain(secret, key.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain(secret, Convert.ToHexStringLower(key.HashSecret()), StringComparison.Ordinal);
    }

    [Fact]
    public void Malformed_keys_are_not_parsed()
    {
        string valid = ApiKey.Generate(CredentialEnvironment.Sandbox).Reveal();
        string?[] malformed =
            [null, "", "key", valid[..^1], valid + "0", valid + "\n", " " + valid, valid.ToUpperInvariant(),
             valid.Replace("sandbox", "other", StringComparison.Ordinal)];

        Assert.All(malformed, text => Assert.Null(ApiKey.Parse(text)));
    }
}
