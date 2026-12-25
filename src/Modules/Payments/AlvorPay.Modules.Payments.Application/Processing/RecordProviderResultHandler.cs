using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Application.Processing;

/// <summary>Step 3 of 3: applies what the provider said.</summary>
public sealed class RecordProviderResultHandler(IPaymentStore store, TimeProvider timeProvider)
{
    /// <returns>Anything but saved means that nothing was recorded and the caller must decide again.</returns>
    public async Task<SaveOutcome> HandleAsync(
        PaymentWork work,
        ProviderResult result,
        string? traceId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(work);
        ArgumentNullException.ThrowIfNull(result);
        Payment payment = await FindAsync(work, cancellationToken);
        PaymentStatus before = payment.Status;
        DateTimeOffset now = timeProvider.GetUtcNow();
        payment.Apply(
            new PaymentEvidence(
                Translate(result.Outcome),
                work.Type == PaymentWorkType.Submit ? TransitionSource.Submission : TransitionSource.StatusCheck,
                result.ProviderReference,
                result.CollectedAmount,
                result.FailureReason),
            traceId,
            now);
        store.Outbox.AnnounceIfFinished(payment, before, now);
        return await store.SaveAsync(cancellationToken);
    }

    /// <summary>Opens a review instead, because the provider's reference belongs to another payment.</summary>
    public async Task<SaveOutcome> RefuseSharedReferenceAsync(
        PaymentWork work,
        ProviderResult result,
        string? traceId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(work);
        ArgumentNullException.ThrowIfNull(result);
        Payment payment = await FindAsync(work, cancellationToken);
        payment.RefuseSharedReference(result.ProviderReference, traceId, timeProvider.GetUtcNow());
        return await store.SaveAsync(cancellationToken);
    }

    private async Task<Payment> FindAsync(PaymentWork work, CancellationToken cancellationToken) =>
        await store.FindAsync(work.PaymentId, cancellationToken)
        ?? throw new InvalidOperationException($"Payment {work.PaymentId} no longer exists.");

    private static PaymentOutcome Translate(ProviderOutcome outcome) => outcome switch
    {
        ProviderOutcome.Accepted => PaymentOutcome.Accepted,
        ProviderOutcome.CustomerActionNeeded => PaymentOutcome.CustomerActionNeeded,
        ProviderOutcome.Succeeded => PaymentOutcome.Succeeded,
        ProviderOutcome.Failed => PaymentOutcome.Failed,
        ProviderOutcome.Expired => PaymentOutcome.Expired,
        _ => PaymentOutcome.Unknown,
    };
}
