namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;

internal static class MessageHeaders
{
    public const string EventVersion = "x-event-version";
    public const string DeliveryAttempt = "x-delivery-attempt";
    public const string TraceParent = "traceparent";
}
