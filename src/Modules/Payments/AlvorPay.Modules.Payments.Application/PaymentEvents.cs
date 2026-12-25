using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Application;

internal static class PaymentEvents
{
    /// <summary>Announces a payment that has just finished. Call it for every change that can finish one.</summary>
    /// <param name="outbox">The outbox that is saved with the payment.</param>
    /// <param name="payment">The payment after the change.</param>
    /// <param name="before">Its status before the change.</param>
    /// <param name="now">The time of the change.</param>
    public static void AnnounceIfFinished(
        this IOutbox outbox,
        Payment payment,
        PaymentStatus before,
        DateTimeOffset now)
    {
        if (before.IsFinal() || !payment.Status.IsFinal())
        {
            return;
        }

        outbox.Add(new PaymentFinished
        {
            Id = Guid.CreateVersion7(now),
            OccurredAt = now,
            MerchantId = payment.MerchantId,
            ApplicationId = payment.ApplicationId,
            PaymentId = payment.Id,
            Status = payment.Status.ToString().ToUpperInvariant(),
        });
    }
}
