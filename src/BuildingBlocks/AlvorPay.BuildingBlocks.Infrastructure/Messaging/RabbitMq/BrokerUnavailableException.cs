namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;

/// <summary>The broker could not be reached, or did not confirm in time. The message may or may not have arrived.</summary>
public sealed class BrokerUnavailableException(string message, Exception innerException)
    : Exception(message, innerException);
