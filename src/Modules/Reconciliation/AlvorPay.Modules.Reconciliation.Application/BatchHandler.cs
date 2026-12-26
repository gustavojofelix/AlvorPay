using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Domain.Time;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Reconciliation.Domain;

namespace AlvorPay.Modules.Reconciliation.Application;

/// <summary>The steps of a comparison. The statement is read between them, with no transaction open.</summary>
public sealed class BatchHandler(IReconciliationStore store, IMoneyRecords records, TimeProvider timeProvider)
{
    /// <summary>Two systems never agree exactly on when something happened.</summary>
    public static readonly TimeSpan Margin = TimeSpan.FromHours(1);

    /// <summary>Longer than reading a statement can take.</summary>
    private static readonly TimeSpan Lease = TimeSpan.FromMinutes(15);

    /// <returns>Null when nothing is due.</returns>
    public async Task<BatchWork?> BeginAsync(CancellationToken cancellationToken)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        if (await store.LockDueBatchAsync(now, cancellationToken) is not { } batch)
        {
            return null;
        }

        batch.Begin(Lease, now);
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess
            ? new BatchWork(
                batch.Id,
                batch.ProviderCode,
                MozambicanDay.StartOf(batch.Day),
                MozambicanDay.StartOf(batch.Day.AddDays(1)))
            : throw new InvalidOperationException($"Batch {batch.Id} was not reserved: {saved.Error.Code}.");
    }

    /// <summary>Read this before the statement, so that a payment that succeeds in between is not missing.</summary>
    public Task<IReadOnlyList<MoneyRecord>> ReadSucceededAsync(BatchWork work, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(work);
        return records.ListSucceededAsync(work.ProviderCode, work.From, work.To, cancellationToken);
    }

    /// <param name="work">The reserved batch.</param>
    /// <param name="succeeded">What succeeded in the period.</param>
    /// <param name="lines">The statement with its margin, or null when there was none.</param>
    /// <param name="cancellationToken">Stops the work.</param>
    public async Task CompleteAsync(
        BatchWork work,
        IReadOnlyList<MoneyRecord> succeeded,
        IReadOnlyList<StatementLine>? lines,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(work);
        ReconciliationBatch batch = await store.FindBatchAsync(work.BatchId, cancellationToken)
            ?? throw new InvalidOperationException($"Batch {work.BatchId} no longer exists.");
        if (batch.Status != BatchStatus.Pending)
        {
            return;
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        if (lines is null)
        {
            batch.RecordMissingStatement(now);
        }
        else
        {
            IReadOnlyList<MoneyRecord> known = await records.FindAsync(
                work.ProviderCode, [.. lines.Select(line => line.Reference)], cancellationToken);
            MatchedStatement matched =
                StatementMatcher.Match(batch.Id, lines, succeeded, known, work.From, work.To, now);
            await ReplaceEarlierAsync(batch, matched, cancellationToken);
            store.Add(matched);
            int agreed = matched.Items.Count(item => item.Finding == MatchResult.Matched);
            batch.Complete(matched.Entries.Count, agreed, matched.Items.Count - agreed, now);
        }

        Result saved = await store.SaveAsync(cancellationToken);
        if (!saved.IsSuccess)
        {
            // The reservation ends after a while, and the comparison then starts again.
            throw new InvalidOperationException($"Batch {batch.Id} was not saved: {saved.Error.Code}.");
        }
    }

    private async Task ReplaceEarlierAsync(
        ReconciliationBatch batch,
        MatchedStatement matched,
        CancellationToken cancellationToken)
    {
        foreach (ReconciliationBatch earlier in
            await store.ListCompletedAsync(batch.ProviderCode, batch.Day, cancellationToken))
        {
            earlier.Supersede();
            ILookup<string, ReconciliationItem> byReference =
                matched.Items.ToLookup(item => item.Reference);
            foreach (ReconciliationItem resolved in
                await store.ListResolvedItemsAsync(earlier.Id, cancellationToken))
            {
                foreach (ReconciliationItem item in byReference[resolved.Reference])
                {
                    item.CopyResolution(resolved);
                }
            }
        }
    }
}
