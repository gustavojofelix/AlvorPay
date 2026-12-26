using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Webhooks.Domain;

/// <summary>One event for one endpoint. It is sent until the merchant accepts it or the attempts run out.</summary>
public sealed class WebhookDelivery : IMerchantOwned
{
    private static readonly TimeSpan[] RetryDelays =
    [
        TimeSpan.FromSeconds(10), TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(15),
        TimeSpan.FromHours(1), TimeSpan.FromHours(2), TimeSpan.FromHours(4), TimeSpan.FromHours(8),
        TimeSpan.FromHours(12),
    ];

    private readonly List<WebhookAttempt> _attempts = [];

    private WebhookDelivery(
        Guid id,
        Guid merchantId,
        Guid endpointId,
        Guid eventId,
        string eventType,
        Guid paymentId,
        Guid? refundId,
        string payload,
        DeliveryStatus status,
        DateTimeOffset createdAt)
    {
        Id = id;
        MerchantId = merchantId;
        EndpointId = endpointId;
        EventId = eventId;
        EventType = eventType;
        PaymentId = paymentId;
        RefundId = refundId;
        Payload = payload;
        Status = status;
        CreatedAt = createdAt;
    }

    public static int MaxAttempts => RetryDelays.Length + 1;

    public Guid Id { get; }

    public Guid MerchantId { get; }

    public Guid EndpointId { get; }

    /// <summary>The same for every attempt, so the merchant can ignore repeats.</summary>
    public Guid EventId { get; }

    public string EventType { get; }

    public Guid PaymentId { get; }

    /// <summary>Only for events about a refund.</summary>
    public Guid? RefundId { get; }

    /// <summary>The exact text that is signed and sent.</summary>
    public string Payload { get; }

    public DeliveryStatus Status { get; private set; }

    /// <summary>Attempts since the delivery was created or last sent again by a person.</summary>
    public int AttemptCount { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset? NextAttemptAt { get; private set; }

    /// <summary>Until when a worker is sending it. Counts towards the endpoint's share of the workers.</summary>
    public DateTimeOffset? LeasedUntil { get; private set; }

    public DateTimeOffset? FinishedAt { get; private set; }

    public IReadOnlyList<WebhookAttempt> Attempts => _attempts;

    public static WebhookDelivery Create(
        WebhookEndpoint endpoint,
        Guid eventId,
        string eventType,
        Guid paymentId,
        Guid? refundId,
        string payload,
        DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        return new WebhookDelivery(
            Guid.CreateVersion7(now),
            endpoint.MerchantId,
            endpoint.Id,
            eventId,
            eventType,
            paymentId,
            refundId,
            payload,
            DeliveryStatus.Pending,
            now)
        {
            NextAttemptAt = now,
        };
    }

    /// <summary>Reserves the delivery for one worker. Save before sending.</summary>
    /// <returns>The attempt to make, or null when nothing should be sent.</returns>
    public WebhookAttempt? Begin(bool isEndpointActive, TimeSpan lease, DateTimeOffset now)
    {
        if (Status != DeliveryStatus.Pending)
        {
            NextAttemptAt = null;
            return null;
        }

        if (!isEndpointActive)
        {
            Finish(DeliveryStatus.Cancelled, now);
            return null;
        }

        // Only possible when the worker stopped during the last attempt.
        if (AttemptCount >= MaxAttempts)
        {
            Finish(DeliveryStatus.Dead, now);
            return null;
        }

        WebhookAttempt attempt = new(Guid.CreateVersion7(now), Id, MerchantId, now);
        _attempts.Add(attempt);
        AttemptCount++;
        LeasedUntil = now + lease;
        NextAttemptAt = LeasedUntil;
        return attempt;
    }

    /// <param name="attemptId">The attempt that finished.</param>
    /// <param name="result">Its result.</param>
    /// <param name="extraDelayPercent">From 0 to 20. Spreads out retries after a shared outage.</param>
    /// <param name="now">The current time.</param>
    public void Record(Guid attemptId, AttemptResult result, int extraDelayPercent, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(result);
        WebhookAttempt attempt = _attempts.Find(candidate => candidate.Id == attemptId)
            ?? throw new ArgumentException("The attempt belongs to another delivery.", nameof(attemptId));
        attempt.Finish(result);
        if (result.IsSuccess)
        {
            // Holds even if the attempt was slow and the delivery has since been given up.
            Finish(DeliveryStatus.Delivered, now);
            return;
        }

        bool isLatest = _attempts.TrueForAll(other => other.StartedAt <= attempt.StartedAt);
        if (Status != DeliveryStatus.Pending || !isLatest)
        {
            return;
        }

        if (AttemptCount >= MaxAttempts)
        {
            Finish(DeliveryStatus.Dead, now);
            return;
        }

        LeasedUntil = null;
        NextAttemptAt = now + (RetryDelays[AttemptCount - 1] * (100 + extraDelayPercent) / 100);
    }

    /// <summary>Starts a new round of attempts for a delivery that was given up.</summary>
    public Result SendAgain(DateTimeOffset now)
    {
        if (Status != DeliveryStatus.Dead)
        {
            return Result.Failure(WebhookErrors.DeliveryNotDead);
        }

        Status = DeliveryStatus.Pending;
        AttemptCount = 0;
        FinishedAt = null;
        NextAttemptAt = now;
        return Result.Success();
    }

    private void Finish(DeliveryStatus status, DateTimeOffset now)
    {
        Status = status;
        FinishedAt = now;
        NextAttemptAt = null;
        LeasedUntil = null;
    }
}
