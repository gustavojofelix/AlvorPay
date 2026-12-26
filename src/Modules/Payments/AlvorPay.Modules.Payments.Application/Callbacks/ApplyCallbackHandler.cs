using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Application.Callbacks;

/// <summary>Applies a callback that the provider's adapter has verified.</summary>
public sealed class ApplyCallbackHandler(IPaymentStore store, TimeProvider timeProvider)
{
    /// <returns>
    /// Success for a repeat too, so that the provider stops sending it. A failure means that nothing was saved.
    /// </returns>
    public async Task<Result> HandleAsync(
        string providerCode,
        VerifiedCallback callback,
        string? traceId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(callback);
        Payment? payment = await store.LockByReferenceAsync(providerCode, callback.Reference, cancellationToken);
        if (payment is null)
        {
            return Result.Failure(PaymentErrors.NotFound);
        }

        // The payment is locked, so a repeat that arrives at the same moment waits and then finds the record.
        if (await store.HasCallbackAsync(providerCode, callback.EventId, cancellationToken))
        {
            return Result.Success();
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        int known = payment.Transitions.Count;
        PaymentOutcome outcome = ProviderEvidence.Translate(callback.Result.Outcome);
        payment.Apply(
            new PaymentEvidence(
                outcome,
                TransitionSource.Callback,
                callback.Result.ProviderReference,
                callback.Result.CollectedAmount,
                callback.Result.FailureReason),
            traceId,
            now);
        store.Add(new ProviderCallbackRecord
        {
            ProviderCode = providerCode,
            EventId = callback.EventId,
            PaymentId = payment.Id,
            Outcome = outcome,
            ReceivedAt = now,
        });
        store.Outbox.AnnounceChanges(payment, known);
        return await store.SaveAsync(cancellationToken) == SaveOutcome.Saved
            ? Result.Success()
            : Result.Failure(PaymentErrors.ConcurrentChange);
    }
}
