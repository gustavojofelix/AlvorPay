using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Domain;
using ApplicationEntity = AlvorPay.Modules.Merchants.Domain.Application;

namespace AlvorPay.Modules.Merchants.Application.Applications;

public sealed class RegisterApplicationHandler(IMerchantStore store, TimeProvider timeProvider)
{
    /// <returns>The new application's ID.</returns>
    public async Task<Result<Guid>> HandleAsync(RegisterApplication request, CancellationToken cancellationToken)
    {
        if (RegisterApplicationValidator.Instance.Check(request) is { } invalid)
        {
            return Result.Failure<Guid>(invalid);
        }

        Merchant? merchant = await store.FindMerchantAsync(request.MerchantId, cancellationToken);
        if (merchant is null)
        {
            return Result.Failure<Guid>(MerchantErrors.MerchantNotFound);
        }

        if (merchant.Status == MerchantStatus.Suspended)
        {
            return Result.Failure<Guid>(MerchantErrors.MerchantSuspended);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        ApplicationEntity application = ApplicationEntity.Register(merchant.Id, request.Name, now);
        store.Add(application);
        store.Outbox.Record(
            request.Actor, "application.registered", "application", application.Id, merchant.Id, now);
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess ? Result.Success(application.Id) : Result.Failure<Guid>(saved.Error);
    }
}
