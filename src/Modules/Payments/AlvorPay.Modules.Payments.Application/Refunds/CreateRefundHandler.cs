using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Payments.Application.Creation;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Application.Refunds;

/// <summary>Reserves the amount on the payment and records the refund. A worker submits it afterwards.</summary>
public sealed class CreateRefundHandler(
    IPaymentStore store,
    IPaymentProviders providers,
    PaymentOptions options,
    TimeProvider timeProvider)
{
    public async Task<Result<IdempotentAnswer<RefundView>>> HandleAsync(
        CreateRefund request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        Payment? found = await store.FindAsync(request.PaymentId, cancellationToken);
        if (found is null || (request.ApplicationId is not null && found.ApplicationId != request.ApplicationId))
        {
            return Result.Failure<IdempotentAnswer<RefundView>>(PaymentErrors.NotFound);
        }

        DateTimeOffset now = timeProvider.GetStorableTime();
        return await IdempotentWork.RunAsync(
            store,
            new IdempotencyScope(found.MerchantId, found.ApplicationId, "refunds.create", request.IdempotencyKey),
            new { request.PaymentId, request.Amount, request.Reason },
            options.IdempotencyKeyLifetime,
            now,
            () => AddAsync(request, now, cancellationToken),
            cancellationToken);
    }

    private async Task<Result<RefundView>> AddAsync(
        CreateRefund request,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        // Two simultaneous refunds wait for each other here, so the second one sees what the first reserved.
        Payment payment = (await store.LockPaymentAsync(request.PaymentId, cancellationToken))!;
        ProviderCapabilities? capabilities = providers.Find(payment.ProviderCode)?.Capabilities;
        long amount = request.Amount ?? payment.RefundableMinorUnits;
        if (capabilities is not { FullRefund: true })
        {
            return Result.Failure<RefundView>(PaymentErrors.RefundNotSupported);
        }

        if (!capabilities.PartialRefund && amount != payment.AmountMinorUnits)
        {
            return Result.Failure<RefundView>(PaymentErrors.PartialRefundNotSupported);
        }

        Result reserved = payment.ReserveRefund(amount, now);
        if (!reserved.IsSuccess)
        {
            return Result.Failure<RefundView>(reserved.Error);
        }

        Refund refund = Refund.Create(payment, amount, request.Reason, request.TraceId, now);
        store.Add(refund);
        store.Outbox.AnnounceChanges(refund, knownTransitions: 0);
        store.Outbox.Record(request.Actor, "refund.requested", "refund", refund.Id, refund.MerchantId, now);
        return Result.Success(RefundView.From(refund));
    }
}
