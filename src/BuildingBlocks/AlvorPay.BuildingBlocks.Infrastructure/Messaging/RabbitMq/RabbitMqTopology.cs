using RabbitMQ.Client;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;

/// <summary>Exchange and queue names, and their declaration. Declaring is safe to repeat.</summary>
public static class RabbitMqTopology
{
    public const string EventsExchange = "alvorpay.events";

    /// <summary>Holds events that no queue is bound to, so a missing consumer never loses them.</summary>
    public const string UnroutedQueue = "alvorpay.unrouted";

    private const string UnroutedExchange = "alvorpay.unrouted";

    public static string DeadLetterQueue(string queue) => $"{queue}.dead";

    // The delay is in the name because a queue's TTL cannot change after it is created.
    public static string RetryQueue(string queue, TimeSpan delay) => $"{queue}.retry.{(long)delay.TotalMilliseconds}";

    internal static async Task DeclareExchangesAsync(IChannel channel, CancellationToken cancellationToken)
    {
        await channel.ExchangeDeclareAsync(
            UnroutedExchange, ExchangeType.Fanout, durable: true, cancellationToken: cancellationToken);
        await DeclareQueueAsync(channel, UnroutedQueue, [], cancellationToken);
        await channel.QueueBindAsync(
            UnroutedQueue, UnroutedExchange, string.Empty, cancellationToken: cancellationToken);
        await channel.ExchangeDeclareAsync(
            EventsExchange,
            ExchangeType.Topic,
            durable: true,
            arguments: new Dictionary<string, object?> { ["alternate-exchange"] = UnroutedExchange },
            cancellationToken: cancellationToken);
    }

    internal static async Task DeclareConsumerQueuesAsync(
        IChannel channel,
        ConsumerQueue consumerQueue,
        IReadOnlyList<TimeSpan> retryDelays,
        CancellationToken cancellationToken)
    {
        string queue = consumerQueue.Name;
        await DeclareQueueAsync(channel, DeadLetterQueue(queue), [], cancellationToken);
        await DeclareQueueAsync(channel, queue, DeadLetterTo(DeadLetterQueue(queue)), cancellationToken);
        foreach (TimeSpan delay in retryDelays)
        {
            Dictionary<string, object?> arguments = DeadLetterTo(queue);
            arguments["x-message-ttl"] = (long)delay.TotalMilliseconds;
            await DeclareQueueAsync(channel, RetryQueue(queue, delay), arguments, cancellationToken);
        }

        await channel.QueueBindAsync(queue, EventsExchange, consumerQueue.RoutingKey, cancellationToken: cancellationToken);
    }

    private static async Task DeclareQueueAsync(
        IChannel channel,
        string queue,
        Dictionary<string, object?> arguments,
        CancellationToken cancellationToken)
    {
        arguments["x-queue-type"] = "quorum";
        await channel.QueueDeclareAsync(
            queue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: arguments,
            cancellationToken: cancellationToken);
    }

    // By default the broker can lose a message while moving it. At-least-once keeps the original until
    // the target confirms, and requires the reject-publish overflow setting.
    private static Dictionary<string, object?> DeadLetterTo(string queue) => new()
    {
        ["x-dead-letter-exchange"] = string.Empty,
        ["x-dead-letter-routing-key"] = queue,
        ["x-dead-letter-strategy"] = "at-least-once",
        ["x-overflow"] = "reject-publish",
    };
}
