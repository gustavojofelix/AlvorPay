namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;

/// <summary>
/// A queue that a consumer in this process reads. The publisher declares them all before it sends anything,
/// so an event can never be published before its consumer's queue exists.
/// </summary>
public sealed record ConsumerQueue(string Name, string RoutingKey);
