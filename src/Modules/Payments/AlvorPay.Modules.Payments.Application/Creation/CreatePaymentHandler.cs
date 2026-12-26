using AlvorPay.BuildingBlocks.Domain.Results;

namespace AlvorPay.Modules.Payments.Application.Creation;

/// <summary>Records a payment and returns at once; a worker submits it afterwards.</summary>
public sealed class CreatePaymentHandler(
    IPaymentStore store,
    PaymentFactory factory,
    PaymentOptions options,
    TimeProvider timeProvider)
{
    public Task<Result<IdempotentAnswer<PaymentView>>> HandleAsync(
        CreatePayment request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        DateTimeOffset now = timeProvider.GetStorableTime();
        return IdempotentWork.RunAsync(
            store,
            new IdempotencyScope(
                request.MerchantId, request.ApplicationId, "payments.create", request.IdempotencyKey),
            new
            {
                request.MerchantReference,
                request.Amount.MinorUnits,
                Currency = request.Amount.Currency.Code,
                Method = request.Method.ToString(),
                request.CustomerPhoneNumber,
                request.Details,
                request.TimeToSubmit,
            },
            options.IdempotencyKeyLifetime,
            now,
            () => factory.AddAsync(request, checkoutSessionId: null, now, cancellationToken),
            cancellationToken);
    }
}
