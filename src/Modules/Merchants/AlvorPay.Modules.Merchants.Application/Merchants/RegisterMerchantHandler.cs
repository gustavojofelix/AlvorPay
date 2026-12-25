using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Application.Merchants;

public sealed class RegisterMerchantHandler(IMerchantStore store, TimeProvider timeProvider)
{
    /// <returns>The new merchant's ID.</returns>
    public async Task<Result<Guid>> HandleAsync(RegisterMerchant request, CancellationToken cancellationToken)
    {
        if (RegisterMerchantValidator.Instance.Check(request) is { } invalid)
        {
            return Result.Failure<Guid>(invalid);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Merchant merchant = Merchant.Register(request.Name, now);
        store.Add(merchant);
        store.Outbox.Record(request.Actor, "merchant.registered", "merchant", merchant.Id, merchant.Id, now);
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess ? Result.Success(merchant.Id) : Result.Failure<Guid>(saved.Error);
    }
}
