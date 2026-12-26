using AlvorPay.BuildingBlocks.Domain.Results;

namespace AlvorPay.Modules.Reconciliation.Domain;

/// <summary>One comparison of a provider's statement with AlvorPay's records, for one Mozambican day.</summary>
public sealed class ReconciliationBatch
{
    public const int MaxAttempts = 5;

    private ReconciliationBatch(
        Guid id,
        string providerCode,
        DateOnly day,
        bool isSimulated,
        BatchStatus status,
        DateTimeOffset createdAt)
    {
        Id = id;
        ProviderCode = providerCode;
        Day = day;
        IsSimulated = isSimulated;
        Status = status;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }

    public string ProviderCode { get; }

    public DateOnly Day { get; }

    /// <summary>The statement describes money that never existed. Never present it as a real settlement.</summary>
    public bool IsSimulated { get; }

    public BatchStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public int AttemptCount { get; private set; }

    /// <summary>When the worker should next look at it. Null once nothing is left to do.</summary>
    public DateTimeOffset? NextActionAt { get; private set; }

    public DateTimeOffset? FinishedAt { get; private set; }

    public string? FailureReason { get; private set; }

    public int EntryCount { get; private set; }

    public int MatchedCount { get; private set; }

    /// <summary>What was found, whether or not it has been resolved since.</summary>
    public int DiscrepancyCount { get; private set; }

    /// <param name="providerCode">Whose statement to read.</param>
    /// <param name="day">The day to compare.</param>
    /// <param name="isSimulated">Whether the statement is made up.</param>
    /// <param name="today">The current Mozambican day.</param>
    /// <param name="now">The current time.</param>
    public static Result<ReconciliationBatch> Create(
        string providerCode,
        DateOnly day,
        bool isSimulated,
        DateOnly today,
        DateTimeOffset now)
    {
        // An unfinished day would show payments as missing. With simulated money that only helps developers.
        if (day > today || (day == today && !isSimulated))
        {
            return Result.Failure<ReconciliationBatch>(ReconciliationErrors.DayNotOver);
        }

        return Result.Success(new ReconciliationBatch(
            Guid.CreateVersion7(now), providerCode, day, isSimulated, BatchStatus.Pending, now)
        {
            NextActionAt = now,
        });
    }

    /// <summary>Reserves the batch for one worker.</summary>
    public void Begin(TimeSpan lease, DateTimeOffset now)
    {
        AttemptCount++;
        NextActionAt = now + lease;
    }

    public void Complete(int entryCount, int matchedCount, int discrepancyCount, DateTimeOffset now)
    {
        EnsurePending();
        Status = BatchStatus.Completed;
        EntryCount = entryCount;
        MatchedCount = matchedCount;
        DiscrepancyCount = discrepancyCount;
        FinishedAt = now;
        NextActionAt = null;
    }

    /// <summary>Records that there was no statement. It is tried again until the attempts run out.</summary>
    public void RecordMissingStatement(DateTimeOffset now)
    {
        EnsurePending();
        if (AttemptCount < MaxAttempts)
        {
            NextActionAt = now + TimeSpan.FromMinutes(1 << (2 * AttemptCount));
            return;
        }

        Status = BatchStatus.Failed;
        FailureReason = "STATEMENT_UNAVAILABLE";
        FinishedAt = now;
        NextActionAt = null;
    }

    /// <summary>A later batch of the same day replaces this one, whose records stay.</summary>
    public void Supersede()
    {
        if (Status == BatchStatus.Completed)
        {
            Status = BatchStatus.Superseded;
        }
    }

    private void EnsurePending()
    {
        if (Status != BatchStatus.Pending)
        {
            throw new InvalidOperationException($"Batch {Id} is already {Status}.");
        }
    }
}
