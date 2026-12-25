using System.ComponentModel.DataAnnotations;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging;

/// <summary>Timing and batch settings for the outbox and consumers.</summary>
public sealed class MessagingOptions
{
    public const string SectionName = "Messaging";

    [Range(1, 1000)]
    public int OutboxBatchSize { get; set; } = 50;

    public TimeSpan OutboxPollingInterval { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>Longest wait between attempts to publish a message the broker keeps refusing.</summary>
    public TimeSpan OutboxMaxRetryDelay { get; set; } = TimeSpan.FromMinutes(5);

    /// <summary>Wait before reconnecting after the broker becomes unavailable.</summary>
    public TimeSpan ReconnectDelay { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>How long published events are kept. Events not yet published are never removed.</summary>
    public TimeSpan OutboxRetention { get; set; } = TimeSpan.FromDays(30);

    /// <summary>How long processed messages are remembered. An older message sent again would look new.</summary>
    public TimeSpan InboxRetention { get; set; } = TimeSpan.FromDays(90);

    [Range(1, 1000)]
    public ushort ConsumerPrefetch { get; set; } = 10;

    /// <summary>
    /// Waits between consumer attempts. After the last one, the message is dead-lettered.
    /// When empty, <see cref="DefaultConsumerRetryDelays"/> applies.
    /// </summary>
    /// <remarks>Configuration binding appends to lists, so a non-empty default here could not be replaced.</remarks>
    public IList<TimeSpan> ConsumerRetryDelays { get; } = [];

    public static IReadOnlyList<TimeSpan> DefaultConsumerRetryDelays { get; } =
        [TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(30), TimeSpan.FromMinutes(5)];

    public IReadOnlyList<TimeSpan> GetConsumerRetryDelays() =>
        ConsumerRetryDelays.Count > 0 ? [.. ConsumerRetryDelays] : DefaultConsumerRetryDelays;
}
