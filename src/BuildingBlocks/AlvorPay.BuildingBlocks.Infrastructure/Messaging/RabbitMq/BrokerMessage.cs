namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;

/// <summary>A message as sent to the broker. An empty exchange addresses a queue directly.</summary>
public sealed record BrokerMessage(
    string Exchange,
    string RoutingKey,
    string? MessageId,
    string? EventType,
    int EventVersion,
    ReadOnlyMemory<byte> Body,
    DateTimeOffset OccurredAt,
    string? TraceParent)
{
    /// <summary>How many times a consumer has received the message, including the coming delivery.</summary>
    public int DeliveryAttempt { get; init; } = 1;
}
