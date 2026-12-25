using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Application.Merchants;

public sealed class ChangeMerchantStatusHandler(IMerchantStore store, TimeProvider timeProvider)
{
    /// <summary>Suspends or reactivates a merchant. Repeating it succeeds without a second audit entry.</summary>
    public async Task<Result> HandleAsync(ChangeMerchantStatus request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        Merchant? merchant = await store.FindMerchantAsync(request.MerchantId, cancellationToken);
        if (merchant is null)
        {
            return Result.Failure(MerchantErrors.MerchantNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        if (!merchant.ChangeStatus(request.Status, now))
        {
            return Result.Success();
        }

        string action = request.Status == MerchantStatus.Suspended ? "merchant.suspended" : "merchant.activated";
        store.Outbox.Record(request.Actor, action, "merchant", merchant.Id, merchant.Id, now);
        return await store.SaveAsync(cancellationToken);
    }
}
