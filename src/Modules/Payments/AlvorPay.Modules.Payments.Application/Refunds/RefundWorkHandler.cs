using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Application.Refunds;

/// <summary>The two saved steps around a call to the provider, which happens with no transaction open.</summary>
public sealed class RefundWorkHandler(IPaymentStore store, PaymentOptions options, TimeProvider timeProvider)
{
    /// <summary>Reserves a due refund and saves what is about to happen.</summary>
    /// <returns>Null when no refund is due.</returns>
    public async Task<RefundWork?> BeginAsync(string? traceId, CancellationToken cancellationToken)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        Refund? refund = await store.LockDueRefundAsync(now, cancellationToken);
        if (refund is null)
        {
            return null;
        }

        Payment payment = await store.FindAsync(refund.PaymentId, cancellationToken)
            ?? throw new InvalidOperationException($"Payment {refund.PaymentId} no longer exists.");
        int known = refund.Transitions.Count;
        PaymentWorkType type = refund.BeginWork(options.WorkLease, traceId, now);
        store.Outbox.AnnounceChanges(refund, known);
        SaveOutcome saved = await store.SaveAsync(cancellationToken);
        if (saved != SaveOutcome.Saved)
        {
            throw new InvalidOperationException($"Work on refund {refund.Id} could not be reserved: {saved}.");
        }

        return new RefundWork(
            type,
            refund.Id,
            refund.PaymentId,
            refund.MerchantId,
            refund.ProviderCode,
            new RefundSubmission(
                refund.Reference,
                payment.Attempts[^1].Reference,
                payment.ProviderReference,
                refund.Amount));
    }

    /// <summary>Applies what the provider said to the refund and to the amount reserved on the payment.</summary>
    /// <returns>Anything but saved means that nothing was recorded and the caller must decide again.</returns>
    public async Task<SaveOutcome> RecordAsync(
        RefundWork work,
        ProviderResult result,
        string? traceId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(work);
        ArgumentNullException.ThrowIfNull(result);

        // Locked first, so the refund that is read afterwards belongs to the same moment as the payment.
        Payment payment = await store.LockPaymentAsync(work.PaymentId, cancellationToken)
            ?? throw new InvalidOperationException($"Payment {work.PaymentId} no longer exists.");
        Refund refund = await store.FindRefundAsync(work.RefundId, cancellationToken)
            ?? throw new InvalidOperationException($"Refund {work.RefundId} no longer exists.");
        DateTimeOffset now = timeProvider.GetUtcNow();
        int known = refund.Transitions.Count;
        bool wasFinal = refund.IsFinal;
        RefundConcern? concern = refund.Apply(
            new RefundEvidence(
                ProviderEvidence.Translate(result.Outcome),
                result.ProviderReference,
                result.CollectedAmount,
                result.FailureReason),
            traceId,
            now);
        if (!wasFinal && refund.IsFinal)
        {
            payment.FinishRefund(refund.AmountMinorUnits, refund.Status == RefundStatus.Succeeded, now);
        }

        if (concern is not null)
        {
            payment.OpenReview(concern.Reason, concern.Details, now);
        }

        store.Outbox.AnnounceChanges(refund, known);
        return await store.SaveAsync(cancellationToken);
    }
}
