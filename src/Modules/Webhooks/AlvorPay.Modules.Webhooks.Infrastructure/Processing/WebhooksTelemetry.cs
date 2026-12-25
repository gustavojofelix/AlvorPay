using System.Diagnostics.Metrics;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Processing;

/// <summary>Metrics for deliveries. Alert on dead deliveries and on the most overdue one.</summary>
public sealed class WebhooksTelemetry
{
    private readonly Counter<long> _attempts;
    private readonly Gauge<long> _dead;
    private readonly Gauge<double> _overdue;

    public WebhooksTelemetry(IMeterFactory meterFactory)
    {
        ArgumentNullException.ThrowIfNull(meterFactory);
        Meter meter = meterFactory.Create("AlvorPay.Webhooks");
        _attempts = meter.CreateCounter<long>("alvorpay.webhooks.attempts");
        _dead = meter.CreateGauge<long>("alvorpay.webhooks.dead");
        _overdue = meter.CreateGauge<double>("alvorpay.webhooks.most_overdue", "s");
    }

    internal void RecordAttempt(bool isSuccess) =>
        _attempts.Add(1, new KeyValuePair<string, object?>("outcome", isSuccess ? "delivered" : "failed"));

    internal void RecordBacklog(long dead, TimeSpan overdue)
    {
        _dead.Record(dead);
        _overdue.Record(overdue.TotalSeconds);
    }
}
