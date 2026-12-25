using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.IntegrationTests.Support;
using Testcontainers.RabbitMq;

namespace AlvorPay.IntegrationTests.Messaging;

/// <summary>Stops and starts a broker of its own, so that other tests keep theirs.</summary>
public sealed class BrokerOutageTests(Containers containers) : IAsyncLifetime
{
    private readonly RabbitMqContainer _broker = Containers.CreateRabbitMq();

    public async ValueTask InitializeAsync() => await _broker.StartAsync();

    public ValueTask DisposeAsync() => _broker.DisposeAsync();

    [Fact]
    public async Task Events_saved_during_an_outage_are_delivered_once_after_it()
    {
        await using MessagingHarness harness =
            await MessagingHarness.StartAsync(containers, dispatch: true, consume: true, _broker);
        await harness.AddToOutboxAsync(ThingHappened.Create());
        await harness.WaitForAsync(async () => await harness.CountEffectsAsync() == 1);

        await MessagingHarness.RunAsync(_broker, "rabbitmqctl", "stop_app");
        await harness.AddToOutboxAsync(ThingHappened.Create(), ThingHappened.Create());
        await Task.Delay(TimeSpan.FromSeconds(1), TestContext.Current.CancellationToken);
        List<OutboxMessage> waiting = (await harness.ReadOutboxAsync()).FindAll(m => m.PublishedAt is null);

        Assert.Equal(2, waiting.Count);
        Assert.All(waiting, message => Assert.Equal(0, message.Attempts));
        Assert.Equal(1, await harness.CountEffectsAsync());

        await MessagingHarness.RunAsync(_broker, "rabbitmqctl", "start_app");
        await harness.WaitForAsync(async () => await harness.CountEffectsAsync() == 3);
        Assert.Equal(3, await harness.CountInboxAsync());
        Assert.All(await harness.ReadOutboxAsync(), message => Assert.NotNull(message.PublishedAt));
    }
}
