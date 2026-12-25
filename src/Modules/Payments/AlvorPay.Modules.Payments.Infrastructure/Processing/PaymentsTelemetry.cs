using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace AlvorPay.Modules.Payments.Infrastructure.Processing;

/// <summary>Traces and metrics for payment processing. Alert on open reviews and overdue payments.</summary>
public sealed class PaymentsTelemetry
{
    public const string Name = "AlvorPay.Payments";

    private readonly Counter<long> _providerResults;
    private readonly Gauge<long> _openReviews;
    private readonly Gauge<double> _overdue;

    public PaymentsTelemetry(IMeterFactory meterFactory)
    {
        ArgumentNullException.ThrowIfNull(meterFactory);
        Meter meter = meterFactory.Create(Name);
        _providerResults = meter.CreateCounter<long>("alvorpay.payments.provider_results");
        _openReviews = meter.CreateGauge<long>("alvorpay.payments.open_reviews");
        _overdue = meter.CreateGauge<double>("alvorpay.payments.most_overdue", "s");
    }

    internal static ActivitySource ActivitySource { get; } = new(Name);

    internal void RecordProviderResult(string provider, string work, string outcome) => _providerResults.Add(
        1,
        new KeyValuePair<string, object?>("provider", provider),
        new KeyValuePair<string, object?>("work", work),
        new KeyValuePair<string, object?>("outcome", outcome));

    internal void RecordBacklog(long openReviews, TimeSpan overdue)
    {
        _openReviews.Record(openReviews);
        _overdue.Record(overdue.TotalSeconds);
    }
}
