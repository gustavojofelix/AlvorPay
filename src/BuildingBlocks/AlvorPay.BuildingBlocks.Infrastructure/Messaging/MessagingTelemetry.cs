using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging;

/// <summary>Traces and metrics for messaging. Dead letters and outbox age are the ones to alert on.</summary>
public sealed class MessagingTelemetry
{
    public const string Name = "AlvorPay.Messaging";

    private readonly Counter<long> _published;
    private readonly Counter<long> _publishFailures;
    private readonly Counter<long> _consumed;
    private readonly Gauge<double> _outboxAge;

    public MessagingTelemetry(IMeterFactory meterFactory)
    {
        ArgumentNullException.ThrowIfNull(meterFactory);
        Meter meter = meterFactory.Create(Name);
        _published = meter.CreateCounter<long>("alvorpay.outbox.published");
        _publishFailures = meter.CreateCounter<long>("alvorpay.outbox.publish_failures");
        _consumed = meter.CreateCounter<long>("alvorpay.consumer.messages");
        _outboxAge = meter.CreateGauge<double>("alvorpay.outbox.oldest_pending_age", "s");
    }

    internal static ActivitySource ActivitySource { get; } = new(Name);

    internal void RecordPublished(string eventType) =>
        _published.Add(1, new KeyValuePair<string, object?>("event", eventType));

    internal void RecordPublishFailure(string eventType) =>
        _publishFailures.Add(1, new KeyValuePair<string, object?>("event", eventType));

    internal void RecordConsumed(string queue, string outcome) =>
        _consumed.Add(
            1,
            new KeyValuePair<string, object?>("queue", queue),
            new KeyValuePair<string, object?>("outcome", outcome));

    internal void RecordOutboxAge(string context, TimeSpan age) =>
        _outboxAge.Record(age.TotalSeconds, new KeyValuePair<string, object?>("context", context));
}
