using System.Text.Json;
using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Inbox;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;
using AlvorPay.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.IntegrationTests.Messaging;

public sealed class ConsumerTests(Containers containers)
{
    private static readonly string DeadLetters = RabbitMqTopology.DeadLetterQueue(MessagingHarness.Queue);

    [Fact]
    public async Task An_event_travels_from_the_outbox_to_its_effect()
    {
        await using MessagingHarness harness =
            await MessagingHarness.StartAsync(containers, dispatch: true, consume: true);

        await harness.AddToOutboxAsync(ThingHappened.Create(), ThingHappened.Create());

        await harness.WaitForAsync(async () => await harness.CountEffectsAsync() == 2);
        Assert.Equal(2, await harness.CountInboxAsync());
    }

    [Fact]
    public async Task A_repeated_delivery_has_one_effect()
    {
        await using MessagingHarness harness = await MessagingHarness.StartAsync(containers, consume: true);
        ThingHappened repeated = ThingHappened.Create();
        ThingHappened last = ThingHappened.Create();

        await harness.PublishAsync(Serialize(repeated));
        await harness.PublishAsync(Serialize(repeated));
        await harness.PublishAsync(Serialize(last));

        // One queue and one consumer keep the order, so the repeat is settled before the last event.
        await harness.WaitForAsync(async () => await harness.CountInboxAsync() == 2);
        Assert.Equal(2, await harness.CountEffectsAsync());
        Assert.Equal(2, harness.Script.Calls);
    }

    [Fact]
    public async Task Simultaneous_deliveries_have_one_effect()
    {
        await using MessagingHarness harness = await MessagingHarness.StartAsync(containers);
        InboxProcessor<TestDbContext, ThingHappened, ThingHappenedHandler> inbox = new(
            harness.Services.GetRequiredService<IServiceScopeFactory>(),
            TimeProvider.System);
        ThingHappened integrationEvent = ThingHappened.Create();

        bool[] processed = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ =>
            inbox.ProcessAsync("consumer", integrationEvent, TestContext.Current.CancellationToken)));

        Assert.Single(processed, isNew => isNew);
        Assert.Equal(1, await harness.CountEffectsAsync());
    }

    [Fact]
    public async Task A_temporary_failure_is_rolled_back_and_retried()
    {
        await using MessagingHarness harness = await MessagingHarness.StartAsync(containers, consume: true);
        harness.Script.Failure = call => call <= 2 ? new TimeoutException("temporary") : null;

        await harness.PublishAsync(Serialize(ThingHappened.Create()));

        await harness.WaitForAsync(async () => await harness.CountInboxAsync() == 1);
        Assert.Equal(3, harness.Script.Calls);
        Assert.Equal(1, await harness.CountEffectsAsync());
        Assert.Equal(0u, await harness.CountMessagesAsync(DeadLetters));
    }

    [Fact]
    public async Task A_lasting_failure_is_dead_lettered_without_effect()
    {
        await using MessagingHarness harness = await MessagingHarness.StartAsync(containers, consume: true);
        harness.Script.Failure = _ => new TimeoutException("lasting");

        await harness.PublishAsync(Serialize(ThingHappened.Create()));

        await harness.WaitForAsync(async () => await harness.CountMessagesAsync(DeadLetters) == 1);
        Assert.Equal(3, harness.Script.Calls);
        Assert.Equal(0, await harness.CountEffectsAsync());
        Assert.Equal(0, await harness.CountInboxAsync());
    }

    [Fact]
    public async Task A_permanent_failure_is_not_retried()
    {
        await using MessagingHarness harness = await MessagingHarness.StartAsync(containers, consume: true);
        harness.Script.Failure = _ => new PermanentMessageException("never");

        await harness.PublishAsync(Serialize(ThingHappened.Create()));

        await harness.WaitForAsync(async () => await harness.CountMessagesAsync(DeadLetters) == 1);
        Assert.Equal(1, harness.Script.Calls);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("null")]
    [InlineData("""{ "occurredAt": "2026-01-01T00:00:00Z", "amount": 1 }""")]
    [InlineData("""{ "id": "00000000-0000-0000-0000-000000000000", "occurredAt": "2026-01-01T00:00:00Z", "amount": 1 }""")]
    public async Task An_invalid_message_is_dead_lettered_without_reaching_the_handler(string body)
    {
        await using MessagingHarness harness = await MessagingHarness.StartAsync(containers, consume: true);

        await harness.PublishAsync(System.Text.Encoding.UTF8.GetBytes(body));

        await harness.WaitForAsync(async () => await harness.CountMessagesAsync(DeadLetters) == 1);
        Assert.Equal(0, harness.Script.Calls);
    }

    private static byte[] Serialize(ThingHappened integrationEvent) =>
        JsonSerializer.SerializeToUtf8Bytes(integrationEvent, JsonSerializerOptions.Web);
}
