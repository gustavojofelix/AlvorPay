using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Payments.Application.Creation;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Application.Checkout;

public sealed class CheckoutHandler(
    IPaymentStore store,
    IPaymentRules paymentRules,
    IPaymentProviders providers,
    PaymentFactory factory,
    PaymentOptions options,
    TimeProvider timeProvider)
{
    public Task<Result<IdempotentAnswer<CheckoutSessionView>>> CreateAsync(
        CreateCheckoutSession request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        DateTimeOffset now = timeProvider.GetStorableTime();
        return IdempotentWork.RunAsync(
            store,
            new IdempotencyScope(
                request.MerchantId, request.ApplicationId, "checkout.create", request.IdempotencyKey),
            new
            {
                request.MerchantReference,
                request.Amount.MinorUnits,
                Currency = request.Amount.Currency.Code,
                request.Methods,
                request.Details,
                request.Lifetime,
            },
            options.IdempotencyKeyLifetime,
            now,
            () => AddSessionAsync(request, now, cancellationToken),
            cancellationToken);
    }

    /// <summary>Starts a payment for a session. The customer chooses only the method and phone number.</summary>
    public async Task<Result<IdempotentAnswer<PaymentView>>> PayAsync(
        CheckoutSession session,
        PaymentMethod method,
        string customerPhoneNumber,
        string idempotencyKey,
        string? traceId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        DateTimeOffset now = timeProvider.GetStorableTime();
        return await IdempotentWork.RunAsync(
            store,
            new IdempotencyScope(
                session.MerchantId, session.ApplicationId, $"checkout.pay:{session.Id:N}", idempotencyKey),
            new { Method = method.ToString(), customerPhoneNumber },
            options.IdempotencyKeyLifetime,
            now,
            () => AddPaymentAsync(session, method, customerPhoneNumber, idempotencyKey, traceId, now, cancellationToken),
            cancellationToken);
    }

    /// <summary>The methods that would work now. Staff can disable one after the session was created.</summary>
    public async Task<IReadOnlyList<string>> GetUsableMethodsAsync(
        CheckoutSession session,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        PaymentRules? rules = await paymentRules.FindAsync(session.ApplicationId, cancellationToken);
        return rules is null or { IsSuspended: true } or { NeedsVerification: true }
            ? []
            : [.. session.Methods.Where(method => IsUsable(method, rules))];
    }

    private async Task<Result<CheckoutSessionView>> AddSessionAsync(
        CreateCheckoutSession request,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        PaymentRules? rules = await paymentRules.FindAsync(request.ApplicationId, cancellationToken);
        if (rules is null or { IsSuspended: true })
        {
            return Result.Failure<CheckoutSessionView>(PaymentErrors.MerchantSuspended);
        }

        if (rules.NeedsVerification)
        {
            return Result.Failure<CheckoutSessionView>(PaymentErrors.MerchantNotVerified);
        }

        if (request.Amount.MinorUnits < rules.MinAmount || request.Amount.MinorUnits > rules.MaxAmount)
        {
            return Result.Failure<CheckoutSessionView>(PaymentErrors.AmountOutsideLimits);
        }

        IReadOnlyList<string> methods = request.Methods.Count > 0 ? request.Methods : rules.Methods;
        string[] usable = [.. methods.Distinct().Where(method => IsUsable(method, rules))];
        if (usable.Length == 0 || (request.Methods.Count > 0 && usable.Length != methods.Distinct().Count()))
        {
            return Result.Failure<CheckoutSessionView>(PaymentErrors.MethodNotEnabled);
        }

        CheckoutSession session = CheckoutSession.Create(
            request.MerchantId,
            request.ApplicationId,
            request.MerchantReference,
            request.Amount.MinorUnits,
            request.Amount.Currency.Code,
            usable,
            request.Details,
            request.Lifetime ?? options.CheckoutLifetime,
            now);
        store.Add(session);
        return Result.Success(CheckoutSessionView.From(session, latest: null, options.CheckoutUrl, now));
    }

    private async Task<Result<PaymentView>> AddPaymentAsync(
        CheckoutSession session,
        PaymentMethod method,
        string customerPhoneNumber,
        string idempotencyKey,
        string? traceId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        // Two browser tabs wait for each other here, so the second one sees the payment of the first.
        IReadOnlyList<PaymentStatus> earlier = await store.LockSessionAsync(session.Id, cancellationToken);
        if (earlier.Contains(PaymentStatus.Succeeded))
        {
            return Result.Failure<PaymentView>(PaymentErrors.SessionPaid);
        }

        if (earlier.Any(status => !status.IsFinal()))
        {
            return Result.Failure<PaymentView>(PaymentErrors.SessionBusy);
        }

        if (session.IsExpired(now))
        {
            return Result.Failure<PaymentView>(PaymentErrors.SessionExpired);
        }

        if (!session.Methods.Contains(method.ToString().ToUpperInvariant())
            || !Currency.TryFromCode(session.CurrencyCode, out Currency? currency))
        {
            return Result.Failure<PaymentView>(PaymentErrors.MethodNotAvailable);
        }

        return await factory.AddAsync(
            new CreatePayment(
                session.MerchantId,
                session.ApplicationId,
                idempotencyKey,
                session.MerchantReference,
                new Money(session.AmountMinorUnits, currency!),
                method,
                customerPhoneNumber,
                traceId)
            { Details = session.Details },
            session.Id,
            now,
            cancellationToken);
    }

    private bool IsUsable(string method, PaymentRules rules) =>
        rules.Methods.Contains(method) && providers.FindForMethod(method) is not null;
}
