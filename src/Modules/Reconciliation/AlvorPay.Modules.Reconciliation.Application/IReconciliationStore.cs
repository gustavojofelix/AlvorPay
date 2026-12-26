using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Reconciliation.Domain;

namespace AlvorPay.Modules.Reconciliation.Application;

/// <summary>Stored batches and items. One instance serves one unit of work.</summary>
public interface IReconciliationStore
{
    IOutbox Outbox { get; }

    Task<bool> HasBatchAsync(string providerCode, DateOnly day, CancellationToken cancellationToken);

    Task<ReconciliationBatch?> FindBatchAsync(Guid batchId, CancellationToken cancellationToken);

    /// <summary>Starts a transaction and locks one due batch.</summary>
    Task<ReconciliationBatch?> LockDueBatchAsync(DateTimeOffset now, CancellationToken cancellationToken);

    /// <returns>The completed batches of a day that nothing has replaced yet.</returns>
    Task<IReadOnlyList<ReconciliationBatch>> ListCompletedAsync(
        string providerCode,
        DateOnly day,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ReconciliationItem>> ListResolvedItemsAsync(
        Guid batchId,
        CancellationToken cancellationToken);

    /// <returns>An item of a batch that nothing has replaced.</returns>
    Task<ReconciliationItem?> FindCurrentItemAsync(Guid itemId, CancellationToken cancellationToken);

    void Add(ReconciliationBatch batch);

    void Add(MatchedStatement statement);

    /// <summary>Saves everything and commits the transaction, if one was started.</summary>
    Task<Result> SaveAsync(CancellationToken cancellationToken);
}
