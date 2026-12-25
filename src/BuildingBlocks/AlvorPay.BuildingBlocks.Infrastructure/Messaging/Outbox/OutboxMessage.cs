namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;

/// <summary>An event saved with the change that caused it and waiting to be published.</summary>
public sealed class OutboxMessage
{
    public required Guid Id { get; init; }

    public required string EventType { get; init; }

    public required int EventVersion { get; init; }

    public required string Payload { get; init; }

    public required DateTimeOffset OccurredAt { get; init; }

    public string? TraceParent { get; init; }

    public int Attempts { get; private set; }

    public DateTimeOffset? NextAttemptAt { get; private set; }

    public DateTimeOffset? PublishedAt { get; private set; }

    public string? LastError { get; private set; }

    internal void MarkPublished(DateTimeOffset now)
    {
        Attempts++;
        PublishedAt = now;
        NextAttemptAt = null;
        LastError = null;
    }

    /// <summary>Schedules another attempt. A message is never abandoned, because it may concern a payment.</summary>
    internal void MarkRefused(DateTimeOffset now, TimeSpan maxDelay, string error)
    {
        Attempts++;
        double seconds = Math.Min(Math.Pow(2, Math.Min(Attempts, 30)), maxDelay.TotalSeconds);
        NextAttemptAt = now.AddSeconds(seconds);
        LastError = error.Length <= OutboxMessageConfiguration.MaxErrorLength
            ? error
            : error[..OutboxMessageConfiguration.MaxErrorLength];
    }
}
