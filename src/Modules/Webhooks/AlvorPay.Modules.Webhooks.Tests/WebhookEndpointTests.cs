using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Webhooks.Domain;

namespace AlvorPay.Modules.Webhooks.Tests;

public sealed class WebhookEndpointTests
{
    private static readonly DateTimeOffset Now = new(2027, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private const string Url = "https://merchant.co.mz/hooks";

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
        Assert.Equal(isAccepted, Register(url, WebhookEventTypes.Default).IsSuccess);

    [Theory]
    [InlineData("payment.succeeded", "refund.failed")]
    [InlineData("payment.created")]
    public void Known_events_can_be_chosen(params string[] events)
    {
        WebhookEndpoint endpoint = Register(Url, WebhookEventTypes.Default).Value;

        Assert.True(endpoint.ChooseEvents(events, Now).IsSuccess);
        Assert.Equal(events, endpoint.Events);
    }

    [Theory]
    [InlineData]
    [InlineData("payment.succeeded", "payment.succeeded")]
    [InlineData("payment.unknown")]
    public void No_repeated_or_unknown_events_are_refused(params string[] events)
    {
        WebhookEndpoint endpoint = Register(Url, WebhookEventTypes.Default).Value;

        Assert.Equal(WebhookErrors.InvalidEvents, endpoint.ChooseEvents(events, Now).Error);
        Assert.Equal(WebhookErrors.InvalidEvents, Register(Url, events).Error);
        Assert.Equal(WebhookEventTypes.Default, endpoint.Events);
    }

    [Fact]
    public void A_secret_is_replaced_by_adding_one_before_revoking_the_other()
    {
        WebhookEndpoint endpoint = Register(Url, WebhookEventTypes.Default).Value;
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

    [Fact]
    public void A_new_address_follows_the_same_rules_and_keeps_the_secrets()
    {
        WebhookEndpoint endpoint = Register(Url, WebhookEventTypes.Default).Value;
        endpoint.AddSecret(Guid.NewGuid(), "key", [1], Now);

        Assert.Equal(WebhookErrors.InvalidUrl, endpoint.ChangeAddress("http://shop.example/hooks", Now).Error);
        Assert.True(endpoint.ChangeAddress("https://new.example/hooks", Now.AddMinutes(1)).IsSuccess);

        Assert.Equal("https://new.example/hooks", endpoint.Url);
        Assert.Single(endpoint.ActiveSecrets);
        Assert.Equal(Now.AddMinutes(1), endpoint.UpdatedAt);
    }

    [Fact]
    public void Pausing_twice_changes_nothing()
    {
        WebhookEndpoint endpoint = Register(Url, WebhookEventTypes.Default).Value;

        Assert.False(endpoint.SetPaused(false, Now));
        Assert.True(endpoint.SetPaused(true, Now));
        Assert.False(endpoint.SetPaused(true, Now.AddMinutes(1)));
        Assert.Equal(Now, endpoint.PausedAt);
        Assert.True(endpoint.SetPaused(false, Now));
        Assert.Null(endpoint.PausedAt);
    }

    private static Result<WebhookEndpoint> Register(string url, IReadOnlyList<string> events) =>
        WebhookEndpoint.Register(Guid.NewGuid(), Guid.NewGuid(), url, events, Now);
}
