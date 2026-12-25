namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;

public interface IMessagePublisher
{
    /// <summary>Sends a message and returns once the broker has confirmed that it is stored.</summary>
    /// <exception cref="BrokerUnavailableException">The broker is unreachable or did not confirm.</exception>
    /// <exception cref="MessageRefusedException">The broker refused or could not route the message.</exception>
    Task PublishAsync(BrokerMessage message, CancellationToken cancellationToken);
}
