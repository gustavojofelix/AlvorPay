using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Domain.Time;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Reconciliation.Domain;

namespace AlvorPay.Modules.Reconciliation.Application;

/// <summary>What staff do with reconciliation. The worker does the comparison itself.</summary>
public sealed class ReconciliationAdministration(
    IReconciliationStore store,
    IProviderStatements statements,
    TimeProvider timeProvider)
{
    /// <summary>Asks for a comparison. Repeating a day replaces the earlier result and keeps its records.</summary>
    public async Task<Result<ReconciliationBatch>> RequestAsync(
        string providerCode,
        DateOnly day,
        Actor actor,
        CancellationToken cancellationToken)
    {
        if (statements.Sources.FirstOrDefault(source => source.ProviderCode == providerCode) is not { } source)
        {
            return Result.Failure<ReconciliationBatch>(ReconciliationErrors.NoStatements);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Result<ReconciliationBatch> created =
            ReconciliationBatch.Create(providerCode, day, source.IsSimulated, MozambicanDay.Of(now), now);
        if (!created.IsSuccess)
        {
            return created;
        }

        store.Add(created.Value);
        store.Outbox.Record(
            actor, "reconciliation.requested", "reconciliation-batch", created.Value.Id, merchantId: null, now);
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess ? created : Result.Failure<ReconciliationBatch>(saved.Error);
    }

    /// <summary>Queues yesterday for every provider that has no batch for it yet.</summary>
    public async Task RequestYesterdayAsync(CancellationToken cancellationToken)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        DateOnly today = MozambicanDay.Of(now);
        DateOnly yesterday = today.AddDays(-1);
        foreach (StatementSource source in statements.Sources)
        {
            if (!await store.HasBatchAsync(source.ProviderCode, yesterday, cancellationToken))
            {
                store.Add(ReconciliationBatch.Create(
                    source.ProviderCode, yesterday, source.IsSimulated, today, now).Value);
            }
        }

        // A conflict means that another worker or a person was faster, which is just as good.
        await store.SaveAsync(cancellationToken);
    }

    public async Task<Result> ResolveAsync(
        Guid itemId,
        string resolution,
        Actor actor,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actor);
        ReconciliationItem? item = await store.FindCurrentItemAsync(itemId, cancellationToken);
        if (item is null)
        {
            return Result.Failure(ReconciliationErrors.ItemNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Result resolved = item.Resolve(resolution, actor.Name, now);
        if (!resolved.IsSuccess)
        {
            return resolved;
        }

        store.Outbox.Record(
            actor, "reconciliation.resolved", "reconciliation-item", item.Id, item.MerchantId, now);
        return await store.SaveAsync(cancellationToken);
    }
}
