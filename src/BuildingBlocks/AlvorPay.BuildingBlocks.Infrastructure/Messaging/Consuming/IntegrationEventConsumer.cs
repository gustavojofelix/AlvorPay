using System.Diagnostics;
using System.Text;
using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Inbox;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.Consuming;

/// <summary>
/// Reads one event type from a queue. Temporary failures wait in retry queues with increasing delays;
/// permanent or repeated failures go to the dead-letter queue. A message is acknowledged only after its
/// effect is committed or a confirmed copy exists elsewhere.
/// </summary>
public sealed partial class IntegrationEventConsumer<TContext, TEvent, THandler>(
    string queue,
    InboxProcessor<TContext, TEvent, THandler> inbox,
    RabbitMqConnection connection,
    IMessagePublisher publisher,
    IOptions<MessagingOptions> options,
    MessagingTelemetry telemetry,
    ILogger<IntegrationEventConsumer<TContext, TEvent, THandler>> logger) : BackgroundService
    where TContext : DbContext
    where TEvent : IntegrationEvent
    where THandler : class, IIntegrationEventHandler<TEvent>
{
    private readonly EventDescriptor _descriptor = EventDescriptor.For(typeof(TEvent));
    private readonly IReadOnlyList<TimeSpan> _retryDelays = options.Value.GetConsumerRetryDelays();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeUntilDisconnectedAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
#pragma warning disable CA1031 // The consumer must reconnect whatever fails.
            catch (Exception exception)
            {
                LogDisconnected(logger, exception, queue);
            }
#pragma warning restore CA1031

            await Task.Delay(options.Value.ReconnectDelay, stoppingToken)
                .ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    private async Task ConsumeUntilDisconnectedAsync(CancellationToken stoppingToken)
    {
        IConnection open = await connection.GetAsync(stoppingToken);
        await using IChannel channel = await open.CreateChannelAsync(cancellationToken: stoppingToken);
        await RabbitMqTopology.DeclareExchangesAsync(channel, stoppingToken);
        await RabbitMqTopology.DeclareConsumerQueuesAsync(
            channel, new ConsumerQueue(queue, _descriptor.RoutingKey), _retryDelays, stoppingToken);
        await channel.BasicQosAsync(0, options.Value.ConsumerPrefetch, global: false, stoppingToken);

        TaskCompletionSource ended = new(TaskCreationOptions.RunContinuationsAsynchronously);
        AsyncEventingBasicConsumer consumer = new(channel);
        consumer.ReceivedAsync += (_, delivery) => HandleDeliveryAsync(channel, delivery, stoppingToken);

        // Covers both a lost connection and a queue deleted while we are reading from it.
        consumer.ShutdownAsync += (_, _) => Complete(ended);
        consumer.UnregisteredAsync += (_, _) => Complete(ended);
        await channel.BasicConsumeAsync(queue, autoAck: false, consumer, stoppingToken);
        LogStarted(logger, queue);

        await ended.Task.WaitAsync(stoppingToken);
    }

    private static Task Complete(TaskCompletionSource source)
    {
        source.TrySetResult();
        return Task.CompletedTask;
    }

    private async Task HandleDeliveryAsync(
        IChannel channel,
        BasicDeliverEventArgs delivery,
        CancellationToken stoppingToken)
    {
        ActivityContext.TryParse(ReadTraceParent(delivery), null, out ActivityContext parent);
        using Activity? activity = MessagingTelemetry.ActivitySource.StartActivity(
            $"process {queue}",
            ActivityKind.Consumer,
            parent);
        try
        {
            string outcome = await ProcessAsync(delivery, stoppingToken);
            await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, stoppingToken);
            telemetry.RecordConsumed(queue, outcome);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Not acknowledged, so the broker delivers it again after the channel closes.
        }
#pragma warning disable CA1031 // The message stays unacknowledged; closing the channel returns it to the queue.
        catch (Exception exception)
        {
            LogUnsettled(logger, exception, queue, delivery.BasicProperties.MessageId);
            activity?.SetStatus(ActivityStatusCode.Error);
            await AbandonAsync(channel);
        }
#pragma warning restore CA1031
    }

    /// <summary>Processes the message, or hands a confirmed copy to a retry or dead-letter queue.</summary>
    private async Task<string> ProcessAsync(BasicDeliverEventArgs delivery, CancellationToken stoppingToken)
    {
        int attempt = ReadAttempt(delivery);
        try
        {
            TEvent integrationEvent = EventSerializer.Deserialize<TEvent>(delivery.Body.Span);
            bool isNew = await inbox.ProcessAsync(queue, integrationEvent, stoppingToken);
            return isNew ? "processed" : "duplicate";
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            throw;
        }
#pragma warning disable CA1031 // Any other handler failure must lead to a retry or a dead letter.
        catch (Exception exception)
        {
            Activity.Current?.SetStatus(ActivityStatusCode.Error);
            if (exception is PermanentMessageException || attempt > _retryDelays.Count)
            {
                LogDeadLettered(logger, exception, delivery.BasicProperties.MessageId, queue, attempt);
                await ForwardAsync(delivery, RabbitMqTopology.DeadLetterQueue(queue), attempt, stoppingToken);
                return "dead_lettered";
            }

            LogRetrying(logger, exception, delivery.BasicProperties.MessageId, queue, attempt);
            string retryQueue = RabbitMqTopology.RetryQueue(queue, _retryDelays[attempt - 1]);
            await ForwardAsync(delivery, retryQueue, attempt + 1, stoppingToken);
            return "retried";
        }
#pragma warning restore CA1031
    }

    private Task ForwardAsync(
        BasicDeliverEventArgs delivery,
        string targetQueue,
        int attempt,
        CancellationToken cancellationToken) =>
        publisher.PublishAsync(
            new BrokerMessage(
                string.Empty,
                targetQueue,
                delivery.BasicProperties.MessageId,
                delivery.BasicProperties.Type,
                _descriptor.Version,
                delivery.Body,
                DateTimeOffset.FromUnixTimeSeconds(delivery.BasicProperties.Timestamp.UnixTime),
                ReadTraceParent(delivery))
            {
                DeliveryAttempt = attempt,
            },
            cancellationToken);

    private static async Task AbandonAsync(IChannel channel)
    {
        try
        {
            await channel.CloseAsync();
        }
#pragma warning disable CA1031 // The channel may already be closed.
        catch (Exception)
        {
            // Nothing left to close.
        }
#pragma warning restore CA1031
    }

    private static int ReadAttempt(BasicDeliverEventArgs delivery) =>
        delivery.BasicProperties.Headers?.TryGetValue(MessageHeaders.DeliveryAttempt, out object? value) == true
        && value is int attempt and > 0
            ? attempt
            : 1;

    private static string? ReadTraceParent(BasicDeliverEventArgs delivery) =>
        delivery.BasicProperties.Headers?.TryGetValue(MessageHeaders.TraceParent, out object? value) == true
        && value is byte[] bytes
            ? Encoding.UTF8.GetString(bytes)
            : null;

    [LoggerMessage(Level = LogLevel.Information, Message = "Consuming from {Queue}")]
    private static partial void LogStarted(ILogger logger, string queue);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The consumer of {Queue} lost its connection and will reconnect")]
    private static partial void LogDisconnected(ILogger logger, Exception exception, string queue);

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Message {MessageId} from {Queue} failed on attempt {Attempt} and will be retried")]
    private static partial void LogRetrying(
        ILogger logger, Exception exception, string? messageId, string queue, int attempt);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Message {MessageId} from {Queue} was dead-lettered after attempt {Attempt}")]
    private static partial void LogDeadLettered(
        ILogger logger, Exception exception, string? messageId, string queue, int attempt);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Message {MessageId} from {Queue} could not be settled and will be redelivered")]
    private static partial void LogUnsettled(ILogger logger, Exception exception, string queue, string? messageId);
}
