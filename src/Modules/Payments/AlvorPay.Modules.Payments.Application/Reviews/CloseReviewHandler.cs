using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Application.Reviews;

public sealed class CloseReviewHandler(IPaymentStore store, TimeProvider timeProvider)
{
    public async Task<Result> HandleAsync(CloseReview request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        Payment? payment = await store.FindByReviewAsync(request.ReviewId, cancellationToken);
        if (payment is null)
        {
            return Result.Failure(PaymentErrors.ReviewNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Result closed = payment.CloseReview(request.ReviewId, request.Resolution, now);
        if (!closed.IsSuccess)
        {
            return closed;
        }

        store.Outbox.Record(
            request.Actor, "payment-review.closed", "payment-review", request.ReviewId, payment.MerchantId, now);
        return await store.SaveAsync(cancellationToken) == SaveOutcome.Saved
            ? Result.Success()
            : Result.Failure(PaymentErrors.ConcurrentChange);
    }
}
