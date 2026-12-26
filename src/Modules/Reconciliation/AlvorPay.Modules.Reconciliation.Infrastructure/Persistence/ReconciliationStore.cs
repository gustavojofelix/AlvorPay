using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.Modules.Reconciliation.Application;
using AlvorPay.Modules.Reconciliation.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;

internal sealed class ReconciliationStore(ReconciliationDbContext context, Outbox<ReconciliationDbContext> outbox)
    : IReconciliationStore
{
    public IOutbox Outbox => outbox;

    public Task<bool> HasBatchAsync(string providerCode, DateOnly day, CancellationToken cancellationToken) =>
        context.Batches.AnyAsync(
            batch => batch.ProviderCode == providerCode && batch.Day == day, cancellationToken);

    public Task<ReconciliationBatch?> FindBatchAsync(Guid batchId, CancellationToken cancellationToken) =>
        context.Batches.SingleOrDefaultAsync(batch => batch.Id == batchId, cancellationToken);

    public async Task<ReconciliationBatch?> LockDueBatchAsync(
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        await context.Database.BeginTransactionAsync(cancellationToken);
        List<Guid> due = await context.Database
            .SqlQuery<Guid>(
                $"""
                SELECT id AS "Value" FROM reconciliation.reconciliation_batches
                WHERE next_action_at <= {now}
                ORDER BY next_action_at
                LIMIT 1
                FOR UPDATE SKIP LOCKED
                """)
            .ToListAsync(cancellationToken);
        return due.Count == 0 ? null : await FindBatchAsync(due[0], cancellationToken);
    }

    public async Task<IReadOnlyList<ReconciliationBatch>> ListCompletedAsync(
        string providerCode,
        DateOnly day,
        CancellationToken cancellationToken) =>
        await context.Batches
            .Where(batch => batch.ProviderCode == providerCode && batch.Day == day
                && batch.Status == BatchStatus.Completed)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ReconciliationItem>> ListResolvedItemsAsync(
        Guid batchId,
        CancellationToken cancellationToken) =>
        await context.Items.AsNoTracking()
            .Where(item => item.BatchId == batchId && item.ResolvedAt != null).ToListAsync(cancellationToken);

    public Task<ReconciliationItem?> FindCurrentItemAsync(Guid itemId, CancellationToken cancellationToken) =>
        context.Items.SingleOrDefaultAsync(
            item => item.Id == itemId && context.Batches.Any(
                batch => batch.Id == item.BatchId && batch.Status == BatchStatus.Completed),
            cancellationToken);

    public void Add(ReconciliationBatch batch) => context.Add(batch);

    public void Add(MatchedStatement statement)
    {
        context.AddRange(statement.Entries);
        context.AddRange(statement.Items);
    }

    public async Task<Result> SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure(ReconciliationErrors.ConcurrentChange);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: ReconciliationBatchConfiguration.PendingIndex,
        })
        {
            return Result.Failure(ReconciliationErrors.AlreadyRunning);
        }

        if (context.Database.CurrentTransaction is { } transaction)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        return Result.Success();
    }
}
