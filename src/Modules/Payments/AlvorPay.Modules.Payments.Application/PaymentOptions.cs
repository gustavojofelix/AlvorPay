namespace AlvorPay.Modules.Payments.Application;

public sealed class PaymentOptions
{
    public const string SectionName = "Payments";

    /// <summary>A payment not submitted within this time expires, for example after a long outage.</summary>
    public TimeSpan TimeToSubmit { get; set; } = TimeSpan.FromMinutes(15);

    public TimeSpan IdempotencyKeyLifetime { get; set; } = TimeSpan.FromDays(7);

    /// <summary>
    /// How long a payment is reserved for the worker handling it. It must be longer than the longest provider
    /// timeout, or a second worker would check a submission that is still running.
    /// </summary>
    public TimeSpan WorkLease { get; set; } = TimeSpan.FromMinutes(5);

    /// <summary>How long an idle worker waits before looking for due payments again.</summary>
    public TimeSpan PollingInterval { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>Payments that one worker process handles at the same time.</summary>
    public int MaxConcurrency { get; set; } = 8;
}
