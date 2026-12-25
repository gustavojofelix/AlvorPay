using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;

/// <summary>Publishes with broker confirmations, one message at a time on one channel.</summary>
public sealed class RabbitMqPublisher(
    RabbitMqConnection connection,
    IEnumerable<ConsumerQueue> consumerQueues,
    IOptions<MessagingOptions> options) : IMessagePublisher, IAsyncDisposable
{
    private static readonly TimeSpan ConfirmationTimeout = TimeSpan.FromSeconds(10);

    private readonly SemaphoreSlim _gate = new(1, 1);
    private IChannel? _channel;

    public async Task PublishAsync(BrokerMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        await _gate.WaitAsync(cancellationToken);
        try
        {
            using CancellationTokenSource timeout =
                CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(ConfirmationTimeout);
            IChannel channel = await GetChannelAsync(timeout.Token);
            await channel.BasicPublishAsync(
                message.Exchange,
                message.RoutingKey,
                mandatory: true,
                CreateProperties(message),
                message.Body,
                timeout.Token);
        }
        catch (PublishException exception)
        {
            string reason = exception.IsReturn ? "No queue accepts the message." : "The broker rejected the message.";
            throw new MessageRefusedException(reason, exception);
        }
        catch (BrokerUnavailableException)
        {
            throw;
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            // The channel is in an unknown state, so the next message starts with a new one.
            await DropChannelAsync();
            throw new BrokerUnavailableException("RabbitMQ did not confirm the message.", exception);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await DropChannelAsync();
        _gate.Dispose();
    }

    private static BasicProperties CreateProperties(BrokerMessage message)
    {
        Dictionary<string, object?> headers = new()
        {
            [MessageHeaders.EventVersion] = message.EventVersion,
            [MessageHeaders.DeliveryAttempt] = message.DeliveryAttempt,
        };
        if (message.TraceParent is not null)
        {
            headers[MessageHeaders.TraceParent] = message.TraceParent;
        }

        return new BasicProperties
        {
            MessageId = message.MessageId,
            Type = message.EventType,
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent,
            Timestamp = new AmqpTimestamp(message.OccurredAt.ToUnixTimeSeconds()),
            Headers = headers,
        };
    }

    private async Task<IChannel> GetChannelAsync(CancellationToken cancellationToken)
    {
        if (_channel is { IsOpen: true })
        {
            return _channel;
        }

        await DropChannelAsync();
        IConnection open = await connection.GetAsync(cancellationToken);
        _channel = await open.CreateChannelAsync(
            new CreateChannelOptions(
                publisherConfirmationsEnabled: true,
                publisherConfirmationTrackingEnabled: true),
            cancellationToken);
        await RabbitMqTopology.DeclareExchangesAsync(_channel, cancellationToken);
        foreach (ConsumerQueue queue in consumerQueues)
        {
            await RabbitMqTopology.DeclareConsumerQueuesAsync(
                _channel, queue, options.Value.GetConsumerRetryDelays(), cancellationToken);
        }

        return _channel;
    }

    private async Task DropChannelAsync()
    {
        IChannel? channel = _channel;
        _channel = null;
        if (channel is null)
        {
            return;
        }

        try
        {
            await channel.DisposeAsync();
        }
#pragma warning disable CA1031 // Closing a broken channel can fail in many ways, and none of them matter.
        catch (Exception)
        {
            // Already unusable.
        }
#pragma warning restore CA1031
    }
}
