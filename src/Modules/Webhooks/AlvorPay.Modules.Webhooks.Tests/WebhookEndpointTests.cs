using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Webhooks.Domain;

namespace AlvorPay.Modules.Webhooks.Tests;

public sealed class WebhookEndpointTests
{
    private static readonly DateTimeOffset Now = new(2027, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData("https://merchant.co.mz/hooks?source=alvorpay", true)]
    [InlineData("https://merchant.co.mz:8443/hooks", true)]
    [InlineData("http://merchant.co.mz/hooks", false)]
    [InlineData("https://user:password@merchant.co.mz/", false)]
    [InlineData("https://merchant.co.mz/#part", false)]
    [InlineData("https://localhost/hooks", false)]
    [InlineData("https://rabbitmq:15672/", false)]
    [InlineData("https://10.0.0.1/", false)]
    [InlineData("https://2130706433/", false)]
    [InlineData("https://0x7f.1/", false)]
    [InlineData("https://[::1]/", false)]
    [InlineData("/hooks", false)]
    [InlineData("", false)]
    public void Only_https_addresses_with_a_domain_name_are_accepted(string url, bool isAccepted) =>
        Assert.Equal(isAccepted, WebhookEndpoint.Register(Guid.NewGuid(), Guid.NewGuid(), url, Now).IsSuccess);

    [Fact]
    public void A_secret_is_replaced_by_adding_one_before_revoking_the_other()
    {
        WebhookEndpoint endpoint =
            WebhookEndpoint.Register(Guid.NewGuid(), Guid.NewGuid(), "https://merchant.co.mz/", Now).Value;
        Guid first = Guid.NewGuid();
        Guid second = Guid.NewGuid();

        Result added = endpoint.AddSecret(first, "k", [1], Now);
        Result last = endpoint.RevokeSecret(first, Now);
        Result addedSecond = endpoint.AddSecret(second, "k", [2], Now);
        Result third = endpoint.AddSecret(Guid.NewGuid(), "k", [3], Now);
        Result revoked = endpoint.RevokeSecret(first, Now);
        Result again = endpoint.RevokeSecret(first, Now);

        Assert.True(added.IsSuccess && addedSecond.IsSuccess && revoked.IsSuccess);
        Assert.Equal(WebhookErrors.LastSecret, last.Error);
        Assert.Equal(WebhookErrors.TooManySecrets, third.Error);
        Assert.Equal(WebhookErrors.SecretNotFound, again.Error);
        Assert.Equal(second, Assert.Single(endpoint.ActiveSecrets).Id);
    }
}
