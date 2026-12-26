using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Payments.Application.Creation;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Application.Cancellation;

public sealed class CancelPaymentHandler(IPaymentStore store, IPaymentProviders providers, TimeProvider timeProvider)
{
    /// <summary>
    /// Cancels at once when nothing was sent to the provider. Otherwise a worker asks the provider, and the
    /// customer can still be faster.
    /// </summary>
    /// <param name="paymentId">The payment.</param>
    /// <param name="applicationId">The application that asks, or null for a member of the merchant.</param>
    /// <param name="traceId">The trace of the request.</param>
    /// <param name="cancellationToken">Cancels the change.</param>
    public async Task<Result<PaymentView>> HandleAsync(
        Guid paymentId,
        Guid? applicationId,
        string? traceId,
        CancellationToken cancellationToken)
    {
        Payment? payment = await store.LockPaymentAsync(paymentId, cancellationToken);
        if (payment is null || (applicationId is not null && payment.ApplicationId != applicationId))
        {
            return Result.Failure<PaymentView>(PaymentErrors.NotFound);
        }

        int known = payment.Transitions.Count;
        bool providerCanCancel = providers.Find(payment.ProviderCode)?.Capabilities.Cancellation == true;
        Result cancelled = payment.RequestCancellation(providerCanCancel, traceId, timeProvider.GetStorableTime());
        if (!cancelled.IsSuccess)
        {
            return Result.Failure<PaymentView>(cancelled.Error);
        }

        store.Outbox.AnnounceChanges(payment, known);
        return await store.SaveAsync(cancellationToken) == SaveOutcome.Saved
            ? Result.Success(PaymentView.From(payment))
            : Result.Failure<PaymentView>(PaymentErrors.ConcurrentChange);
    }
}
