using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Application;

internal static class PaymentEvents
{
    /// <summary>Announces every status change since a moment. Call it wherever a payment can change.</summary>
    /// <param name="outbox">The outbox that is saved with the payment.</param>
    /// <param name="payment">The payment after the change.</param>
    /// <param name="knownTransitions">How many transitions it had before the change.</param>
    public static void AnnounceChanges(this IOutbox outbox, Payment payment, int knownTransitions)
    {
        foreach (PaymentTransition change in payment.Transitions.Skip(knownTransitions))
        {
            string status = change.ToStatus.ToString().ToUpperInvariant();
            outbox.Add(change.ToStatus.IsFinal()
                ? new PaymentFinished
                {
                    Id = Guid.CreateVersion7(change.OccurredAt),
                    OccurredAt = change.OccurredAt,
                    MerchantId = payment.MerchantId,
                    ApplicationId = payment.ApplicationId,
                    PaymentId = payment.Id,
                    Status = status,
                }
                : new PaymentProgressed
                {
                    Id = Guid.CreateVersion7(change.OccurredAt),
                    OccurredAt = change.OccurredAt,
                    MerchantId = payment.MerchantId,
                    ApplicationId = payment.ApplicationId,
                    PaymentId = payment.Id,
                    Status = status,
                });
        }
    }

    public static void AnnounceChanges(this IOutbox outbox, Refund refund, int knownTransitions)
    {
        foreach (RefundTransition change in refund.Transitions.Skip(knownTransitions))
        {
            outbox.Add(new RefundStatusChanged
            {
                Id = Guid.CreateVersion7(change.OccurredAt),
                OccurredAt = change.OccurredAt,
                MerchantId = refund.MerchantId,
                ApplicationId = refund.ApplicationId,
                RefundId = refund.Id,
                PaymentId = refund.PaymentId,
                Status = change.ToStatus.ToString().ToUpperInvariant(),
            });
        }
    }
}
