using System.Diagnostics;
using System.Text;
using System.Text.Json;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Inbox;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;
using AlvorPay.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;

namespace AlvorPay.IntegrationTests.Messaging;

public sealed class OutboxTests(Containers containers)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_rolled_back_change_leaves_no_event()
    {
        await using MessagingHarness harness = await MessagingHarness.StartAsync(containers);

        await harness.QueryAsync(async (context, services) =>
        {
            await using IDbContextTransaction transaction =
                await context.Database.BeginTransactionAsync(Cancellation);
            context.Effects.Add(new Effect { EventId = Guid.NewGuid(), Amount = 1 });
            services.GetRequiredService<Outbox<TestDbContext>>().Add(ThingHappened.Create());
            await context.SaveChangesAsync(Cancellation);
            await transaction.RollbackAsync(Cancellation);
            return 0;
        });

        Assert.Equal(0, await harness.CountEffectsAsync());
        Assert.Empty(await harness.ReadOutboxAsync());
    }

    [Fact]
    public async Task An_event_without_a_consumer_is_kept_with_its_metadata()
    {
        await using MessagingHarness harness = await MessagingHarness.StartAsync(containers);
        ThingHappened integrationEvent = ThingHappened.Create(amount: 15000);
        using Activity activity = new("request");
        activity.SetIdFormat(ActivityIdFormat.W3C).Start();
        await harness.AddToOutboxAsync(integrationEvent);

        int published = await Processor(harness).ProcessBatchAsync(Cancellation);
        BasicGetResult? message = await harness.TakeMessageAsync(RabbitMqTopology.UnroutedQueue);

        Assert.Equal(1, published);
        Assert.NotNull((await harness.ReadOutboxAsync()).Single().PublishedAt);
        Assert.NotNull(message);
        Assert.Equal(integrationEvent.Id.ToString(), message.BasicProperties.MessageId);
        Assert.Equal("tests.thing-happened", message.BasicProperties.Type);
        Assert.Equal(DeliveryModes.Persistent, message.BasicProperties.DeliveryMode);
        string traceParent = Encoding.UTF8.GetString((byte[])message.BasicProperties.Headers!["traceparent"]!);
        Assert.Contains(activity.TraceId.ToString(), traceParent, StringComparison.Ordinal);
        ThingHappened? received =
            JsonSerializer.Deserialize<ThingHappened>(message.Body.Span, JsonSerializerOptions.Web);
        Assert.Equal(integrationEvent.Amount, received?.Amount);
        Assert.Equal(integrationEvent.MerchantId, received?.MerchantId);
    }

    [Fact]
    public async Task Clean_up_removes_old_records_but_never_an_unpublished_event()
    {
        await using MessagingHarness harness = await MessagingHarness.StartAsync(containers);
        DateTimeOffset now = DateTimeOffset.UtcNow;
        await harness.AddToOutboxAsync(ThingHappened.Create(1), ThingHappened.Create(2));
        await Processor(harness).ProcessBatchAsync(Cancellation);
        await harness.AddToOutboxAsync(ThingHappened.Create(3));
        await harness.QueryAsync(async context =>
        {
            Guid old = await context.Set<OutboxMessage>().Where(message => message.PublishedAt != null)
                .Select(message => message.Id).FirstAsync(Cancellation);
            await context.Set<OutboxMessage>().Where(message => message.Id == old)
                .ExecuteUpdateAsync(set => set.SetProperty(message => message.PublishedAt, now.AddDays(-31)), Cancellation);
            foreach (int age in new[] { 89, 91 })
            {
                context.Add(new InboxMessage
                {
                    Consumer = $"{age}",
                    MessageId = Guid.NewGuid(),
                    ProcessedAt = now.AddDays(-age),
                });
            }

            return await context.SaveChangesAsync(Cancellation);
        });
        using MessagingCleanup<TestDbContext> cleanup =
            ActivatorUtilities.CreateInstance<MessagingCleanup<TestDbContext>>(harness.Services);

        await cleanup.RunOnceAsync(Cancellation);

        Assert.Equal(2, (await harness.ReadOutboxAsync()).Count);
        Assert.Single(await harness.ReadOutboxAsync(), message => message.PublishedAt is null);
        Assert.Equal("89", (await harness.QueryAsync(
            context => context.Set<InboxMessage>().SingleAsync(Cancellation))).Consumer);
    }

    [Fact]
    public async Task Two_dispatchers_never_publish_the_same_event_twice()
    {
        await using MessagingHarness harness = await MessagingHarness.StartAsync(containers);
        await harness.AddToOutboxAsync([.. Enumerable.Range(1, 200).Select(i => ThingHappened.Create(i))]);

        int[] totals = await Task.WhenAll(DrainAsync(harness), DrainAsync(harness));

        Assert.Equal(200, totals.Sum());
        Assert.All(await harness.ReadOutboxAsync(), message => Assert.Equal(1, message.Attempts));
        Assert.Equal(200u, await harness.CountMessagesAsync(RabbitMqTopology.UnroutedQueue));
    }

    [Fact]
    public async Task A_message_no_queue_accepts_is_reported_and_the_publisher_keeps_working()
    {
        await using MessagingHarness harness = await MessagingHarness.StartAsync(containers);
        IMessagePublisher publisher = harness.Services.GetRequiredService<IMessagePublisher>();
        BrokerMessage message = new(
            string.Empty, "missing-queue", null, null, 1, "{}"u8.ToArray(), DateTimeOffset.UtcNow, null);

        await Assert.ThrowsAsync<MessageRefusedException>(() => publisher.PublishAsync(message, Cancellation));
        await harness.PublishAsync("{}"u8.ToArray());

        Assert.Equal(1u, await harness.CountMessagesAsync(RabbitMqTopology.UnroutedQueue));
    }

    [Fact]
    public async Task An_event_published_before_its_consumer_starts_still_reaches_the_consumers_queue()
    {
        await using MessagingHarness harness =
            await MessagingHarness.StartAsync(containers, consume: true, startHost: false);
        await harness.AddToOutboxAsync(ThingHappened.Create());

        await Processor(harness).ProcessBatchAsync(Cancellation);

        Assert.Equal(0u, await harness.CountMessagesAsync(RabbitMqTopology.UnroutedQueue));
        Assert.Equal(1u, await harness.CountMessagesAsync(MessagingHarness.Queue));
    }

    private static OutboxProcessor<TestDbContext> Processor(MessagingHarness harness) =>
        harness.Services.GetRequiredService<OutboxProcessor<TestDbContext>>();

    private static async Task<int> DrainAsync(MessagingHarness harness)
    {
        int total = 0;
        int published;
        do
        {
            published = await Processor(harness).ProcessBatchAsync(Cancellation);
            total += published;
        }
        while (published > 0);

        return total;
    }
}
