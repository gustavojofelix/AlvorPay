using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using AlvorPay.Modules.Webhooks.Application;
using AlvorPay.Modules.Webhooks.Application.Delivery;
using AlvorPay.Modules.Webhooks.Infrastructure;
using AlvorPay.Modules.Webhooks.Infrastructure.Sending;

namespace AlvorPay.Modules.Webhooks.Tests;

public sealed class SecurityTests
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public void Signatures_match_one_calculated_with_openssl()
    {
        // printf '%s' '1767261600.{"id":"1"}' | openssl dgst -sha256 -hmac 'whsec_test'
        const string expected = "v1=0f65c88a9f4b97fde6989c5e644d682daf513f4103e018bf51d3170cded1e794";

        string one = WebhookSigner.Sign(["whsec_test"], 1767261600, """{"id":"1"}""");
        string two = WebhookSigner.Sign(["whsec_new", "whsec_test"], 1767261600, """{"id":"1"}""");

        Assert.Equal(expected, one);
        Assert.Equal(expected, two.Split(',')[1]);
    }

    [Theory]
    [InlineData("8.8.8.8", true)]
    [InlineData("172.32.0.1", true)]
    [InlineData("2606:4700::1111", true)]
    [InlineData("::ffff:8.8.8.8", true)]
    [InlineData("0.0.0.0", false)]
    [InlineData("10.1.2.3", false)]
    [InlineData("100.64.0.1", false)]
    [InlineData("127.0.0.1", false)]
    [InlineData("169.254.169.254", false)]
    [InlineData("172.16.0.1", false)]
    [InlineData("192.168.1.1", false)]
    [InlineData("224.0.0.1", false)]
    [InlineData("255.255.255.255", false)]
    [InlineData("::1", false)]
    [InlineData("::", false)]
    [InlineData("::ffff:127.0.0.1", false)]
    [InlineData("64:ff9b::7f00:1", false)]
    [InlineData("2002:7f00:1::", false)]
    [InlineData("2001:0:7f00:1::", false)]
    [InlineData("fc00::1", false)]
    [InlineData("fe80::1", false)]
    [InlineData("ff02::1", false)]
    public void Only_public_addresses_are_allowed(string address, bool isPublic) =>
        Assert.Equal(isPublic, PublicAddress.IsPublic(IPAddress.Parse(address)));

    [Fact]
    public async Task A_public_name_that_leads_to_a_private_address_is_never_contacted()
    {
        using TcpListener listener = new(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        using HttpClient client = new(WebhookHttpHandler.Create(
            (_, _) => Task.FromResult(new[] { IPAddress.Loopback, IPAddress.Parse("10.0.0.1") }),
            PublicAddress.IsPublic));

        HttpRequestException exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => client.GetAsync($"https://merchant.co.mz:{port}/", Cancellation));

        Assert.IsType<BlockedAddressException>(exception.InnerException);
        Assert.False(listener.Pending());
    }

    [Fact]
    public void Secrets_survive_a_change_of_encryption_key_and_cannot_be_swapped()
    {
        WebhookOptions options = new() { ActiveEncryptionKey = "old" };
        options.EncryptionKeys["old"] = AesSecretProtector.GenerateKey();
        AesSecretProtector protector = new(options);
        Guid id = Guid.NewGuid();
        ProtectedSecret stored = protector.Protect(id, "whsec_x");
        options.EncryptionKeys["new"] = AesSecretProtector.GenerateKey();
        options.ActiveEncryptionKey = "new";

        Assert.Equal("whsec_x", protector.Unprotect(id, stored));
        Assert.Equal("new", protector.Protect(id, "whsec_x").EncryptionKeyId);
        Assert.NotEqual(protector.Protect(id, "a").EncryptedValue, protector.Protect(id, "a").EncryptedValue);
        Assert.ThrowsAny<CryptographicException>(() => protector.Unprotect(Guid.NewGuid(), stored));
        stored.EncryptedValue[^1] ^= 1;
        Assert.ThrowsAny<CryptographicException>(() => protector.Unprotect(id, stored));
    }

    [Theory]
    [InlineData("")]
    [InlineData("replace-with-generated-key")]
    [InlineData("c2hvcnQ=")]
    public void A_missing_or_weak_encryption_key_is_refused(string key)
    {
        WebhookOptions options = new() { ActiveEncryptionKey = "local" };
        options.EncryptionKeys["local"] = key;

        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() => AesSecretProtector.Validate(options));

        Assert.Contains("generate-encryption-key", exception.Message, StringComparison.Ordinal);
    }
}
