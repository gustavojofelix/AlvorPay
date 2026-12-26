using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Domain.Time;
using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Application.Creation;

/// <summary>Checks everything that can refuse a new payment, then adds it to the store without saving.</summary>
public sealed class PaymentFactory(
    IPaymentStore store,
    IPaymentProviders providers,
    IProviderAvailability availability,
    IPaymentRules paymentRules,
    PaymentOptions options)
{
    public async Task<Result<PaymentView>> AddAsync(
        CreatePayment request,
        Guid? checkoutSessionId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        string method = request.Method.ToString().ToUpperInvariant();
        ProviderDescription? provider = providers.FindForMethod(method);
        PaymentRules? rules = await paymentRules.FindAsync(request.ApplicationId, cancellationToken);
        Error? refusal = rules switch
        {
            null or { IsSuspended: true } => PaymentErrors.MerchantSuspended,
            { NeedsVerification: true } => PaymentErrors.MerchantNotVerified,
            _ when provider is null => PaymentErrors.MethodNotAvailable,
            _ when !rules.Methods.Contains(method) => PaymentErrors.MethodNotEnabled,
            _ when request.Amount.MinorUnits < rules.MinAmount || request.Amount.MinorUnits > rules.MaxAmount =>
                PaymentErrors.AmountOutsideLimits,
            _ => null,
        };
        if (refusal is not null)
        {
            return Result.Failure<PaymentView>(refusal);
        }

        if (!await availability.IsAvailableAsync(provider!.Code, cancellationToken))
        {
            return Result.Failure<PaymentView>(PaymentErrors.MethodNotAvailable);
        }

        if (rules!.DailyAmount is { } dailyAmount)
        {
            DateOnly today = MozambicanDay.Of(now);
            long collected = await store.SumDayForUpdateAsync(
                request.MerchantId,
                MozambicanDay.StartOf(today),
                MozambicanDay.StartOf(today.AddDays(1)),
                cancellationToken);
            if (request.Amount.MinorUnits > dailyAmount - collected)
            {
                return Result.Failure<PaymentView>(PaymentErrors.DailyLimitReached);
            }
        }

        Payment payment = Payment.Create(
            request.MerchantId,
            request.ApplicationId,
            request.MerchantReference,
            request.Amount,
            request.Method,
            request.CustomerPhoneNumber,
            provider.Code,
            request.TimeToSubmit ?? options.TimeToSubmit,
            request.TraceId,
            now,
            request.Details,
            checkoutSessionId);
        store.Add(payment);
        store.Outbox.AnnounceChanges(payment, knownTransitions: 0);
        return Result.Success(PaymentView.From(payment));
    }
}
