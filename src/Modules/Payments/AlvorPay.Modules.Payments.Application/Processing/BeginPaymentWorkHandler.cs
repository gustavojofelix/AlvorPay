using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Application.Processing;

/// <summary>
/// Step 1 of 3: reserves a due payment and saves what is about to happen. Step 2 calls the provider with no
/// transaction open. A crash after this step leads to a status check, never to a second submission.
/// </summary>
public sealed class BeginPaymentWorkHandler(IPaymentStore store, PaymentOptions options, TimeProvider timeProvider)
{
    /// <returns>Null when no payment is due.</returns>
    public async Task<PaymentWork?> HandleAsync(string? traceId, CancellationToken cancellationToken)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        Payment? payment = await store.LockDuePaymentAsync(now, cancellationToken);
        if (payment is null)
        {
            return null;
        }

        PaymentStatus before = payment.Status;
        PaymentWorkType type = payment.BeginWork(options.WorkLease, traceId, now);
        store.Outbox.AnnounceIfFinished(payment, before, now);
        SaveOutcome saved = await store.SaveAsync(cancellationToken);
        if (saved != SaveOutcome.Saved)
        {
            throw new InvalidOperationException($"Work on payment {payment.Id} could not be reserved: {saved}.");
        }

        // An expired payment was never submitted, so it has no attempt to describe.
        string reference = payment.Attempts.Count > 0 ? payment.Attempts[^1].Reference : string.Empty;
        return new PaymentWork(
            type,
            payment.Id,
            payment.MerchantId,
            payment.ProviderCode,
            new PaymentSubmission(
                reference,
                payment.Method.ToString().ToUpperInvariant(),
                payment.Amount,
                payment.CustomerPhoneNumber));
    }
}
