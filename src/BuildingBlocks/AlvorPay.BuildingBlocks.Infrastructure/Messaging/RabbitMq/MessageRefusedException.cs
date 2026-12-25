namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;

/// <summary>The broker is reachable but did not accept this message.</summary>
public sealed class MessageRefusedException(string message, Exception innerException)
    : Exception(message, innerException);
