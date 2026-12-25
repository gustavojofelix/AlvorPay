using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Application.Merchants;

public sealed class ChangePaymentMethodHandler(IMerchantStore store, TimeProvider timeProvider)
{
    /// <summary>
    /// Enables or disables a method for new payments. Repeating it succeeds without a second audit entry.
    /// </summary>
    public async Task<Result> HandleAsync(ChangePaymentMethod request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!PaymentMethods.All.Contains(request.Method))
        {
            return Result.Failure(MerchantErrors.UnknownPaymentMethod);
        }

        Merchant? merchant = await store.FindMerchantAsync(request.MerchantId, cancellationToken);
        if (merchant is null)
        {
            return Result.Failure(MerchantErrors.MerchantNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        if (!merchant.ChangePaymentMethod(request.Method, request.IsEnabled, now))
        {
            return Result.Success();
        }

        // The audit record has no free-text field, so the action names the method.
        string change = request.IsEnabled ? "enabled" : "disabled";
        store.Outbox.Record(
            request.Actor,
            $"merchant.payment-method-{change}:{request.Method}",
            "merchant",
            merchant.Id,
            merchant.Id,
            now);
        return await store.SaveAsync(cancellationToken);
    }
}
