using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Callbacks;
using AlvorPay.Modules.Payments.Application.Cancellation;
using AlvorPay.Modules.Payments.Application.Creation;
using AlvorPay.Modules.Payments.Application.Processing;
using AlvorPay.Modules.Payments.Application.Refunds;
using AlvorPay.Modules.Payments.Application.Reviews;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Tests;

public sealed class HandlerTests
{
    private static readonly CreatePayment Request = new(
        Guid.NewGuid(), Guid.NewGuid(), "key-1", "ORDER-1",
        new Money(15000, Currency.Mzn), PaymentMethod.Mpesa, "258841234567", TraceId: null);

    private readonly FakePaymentStore _store = new();
    private readonly FakePaymentRules _rules = new();
    private readonly FakePaymentProviders _providers = new();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Creating_saves_the_payment_and_its_key_together()
    {
        IdempotentAnswer<PaymentView> created = (await CreateAsync(Request)).Value;

        Assert.False(created.IsReplay);
        Assert.Equal("TEST", Assert.Single(_store.Payments).ProviderCode);
        IdempotencyRecord record = Assert.Single(_store.Records);
        Assert.Equal(TimeSpan.FromDays(7), record.ExpiresAt - record.CreatedAt);
        Assert.DoesNotContain("258841234567", record.Response, StringComparison.Ordinal);
        Assert.Equal(1, _store.Saves);
    }

    [Fact]
    public async Task Repeating_replays_even_after_the_merchant_is_suspended()
    {
        IdempotentAnswer<PaymentView> first = (await CreateAsync(Request)).Value;

        _rules.Rules = _rules.Rules! with { IsSuspended = true };
        IdempotentAnswer<PaymentView> second = (await CreateAsync(Request)).Value;

        Assert.True(second.IsReplay);
        Assert.Equal(first.Value, second.Value);
        Assert.Single(_store.Payments);
    }

    [Fact]
    public async Task Changing_any_field_makes_the_key_reused()
    {
        await CreateAsync(Request);
        CreatePayment[] changes =
        [
            Request with { MerchantReference = "ORDER-2" },
            Request with { Amount = new Money(15001, Currency.Mzn) },
            Request with { Method = PaymentMethod.Emola },
            Request with { CustomerPhoneNumber = "258841234568" },
        ];

        foreach (CreatePayment change in changes)
        {
            Assert.Equal(PaymentErrors.KeyReused, (await CreateAsync(change)).Error);
        }

        Assert.Single(_store.Payments);
    }

    [Fact]
    public async Task Refused_requests_store_nothing()
    {
        PaymentRules rules = _rules.Rules!;
        foreach ((PaymentRules? changed, Error expected) in new (PaymentRules?, Error)[]
        {
            (null, PaymentErrors.MerchantSuspended),
            (rules with { IsSuspended = true }, PaymentErrors.MerchantSuspended),
            (rules with { NeedsVerification = true }, PaymentErrors.MerchantNotVerified),
            (rules with { Methods = [] }, PaymentErrors.MethodNotEnabled),
            (rules with { MinAmount = 15001 }, PaymentErrors.AmountOutsideLimits),
            (rules with { MaxAmount = 14999 }, PaymentErrors.AmountOutsideLimits),
            (rules with { DailyAmount = 14999 }, PaymentErrors.DailyLimitReached),
        })
        {
            _rules.Rules = changed;
            Assert.Equal(expected, (await CreateAsync(Request)).Error);
        }

        _rules.Rules = rules;
        Assert.Equal(
            PaymentErrors.MethodNotAvailable, (await CreateAsync(Request with { Method = PaymentMethod.Visa })).Error);
        _providers.IsAvailable = false;
        Assert.Equal(PaymentErrors.MethodNotAvailable, (await CreateAsync(Request)).Error);
        _store.IsBusy = true;
        Assert.Equal(PaymentErrors.KeyInProgress, (await CreateAsync(Request)).Error);

        Assert.Empty(_store.Payments);
        Assert.Empty(_store.Records);
        Assert.Equal(0, _store.Saves);
    }

    [Theory]
    [InlineData(ProviderOutcome.Unknown, PaymentStatus.Processing)]
    [InlineData(ProviderOutcome.Accepted, PaymentStatus.Processing)]
    [InlineData(ProviderOutcome.CustomerActionNeeded, PaymentStatus.Pending)]
    [InlineData(ProviderOutcome.Succeeded, PaymentStatus.Succeeded)]
    [InlineData(ProviderOutcome.Failed, PaymentStatus.Failed)]
    [InlineData(ProviderOutcome.Expired, PaymentStatus.Expired)]
    [InlineData((ProviderOutcome)99, PaymentStatus.Processing)]
    public async Task Work_is_saved_before_the_provider_is_called_and_its_result_afterwards(
        ProviderOutcome outcome,
        PaymentStatus expected)
    {
        await CreateAsync(Request);
        Payment payment = _store.Payments[0];

        PaymentWork work = (await new BeginPaymentWorkHandler(_store, new PaymentOptions(), TimeProvider.System)
            .HandleAsync(null, Cancellation))!;
        int savesBeforeCall = _store.Saves;
        await new RecordProviderResultHandler(_store, TimeProvider.System)
            .HandleAsync(work, new ProviderResult(outcome), null, Cancellation);

        Assert.Equal(PaymentWorkType.Submit, work.Type);
        Assert.Equal(payment.Attempts[0].Reference, work.Submission.Reference);
        Assert.Equal(2, savesBeforeCall);
        Assert.Equal(expected, payment.Status);
        Assert.Equal(expected.IsFinal() ? 1 : 0, Finished().Count);
    }

    [Fact]
    public async Task A_payment_is_announced_once_even_if_the_result_arrives_twice()
    {
        await CreateAsync(Request);
        PaymentWork work = await BeginAsync();
        ProviderResult result = new(ProviderOutcome.Succeeded, "REF", Request.Amount);

        await RecordAsync(work, result);
        await RecordAsync(work, result);
        await RecordAsync(work, new ProviderResult(ProviderOutcome.Failed));

        PaymentFinished finished = Assert.Single(Finished());
        Assert.Equal(work.PaymentId, finished.PaymentId);
        Assert.Equal(Request.ApplicationId, finished.ApplicationId);
        Assert.Equal("SUCCEEDED", finished.Status);
    }

    [Fact]
    public async Task Every_status_is_announced_in_order()
    {
        await CreateAsync(Request);
        await RecordAsync(await BeginAsync(), new ProviderResult(ProviderOutcome.Accepted));

        Assert.Equal(
            ["CREATED", "PENDING", "PROCESSING"],
            _store.Events.Cast<PaymentProgressed>().Select(progress => progress.Status));
    }

    [Fact]
    public async Task The_daily_limit_counts_what_was_created_today()
    {
        _rules.Rules = _rules.Rules! with { DailyAmount = 30000 };

        Assert.True((await CreateAsync(Request)).IsSuccess);
        Assert.True((await CreateAsync(Request with { IdempotencyKey = "key-2" })).IsSuccess);
        Assert.Equal(
            PaymentErrors.DailyLimitReached, (await CreateAsync(Request with { IdempotencyKey = "key-3" })).Error);
    }

    [Fact]
    public async Task A_callback_is_applied_once_and_an_unknown_reference_is_refused()
    {
        await CreateAsync(Request);
        PaymentWork work = await BeginAsync();
        ApplyCallbackHandler handler = new(_store, TimeProvider.System);
        VerifiedCallback callback = new(
            "event-1", work.Submission.Reference, new ProviderResult(ProviderOutcome.Succeeded, "REF", Request.Amount));

        Assert.True((await handler.HandleAsync("TEST", callback, null, Cancellation)).IsSuccess);
        Assert.True((await handler.HandleAsync("TEST", callback, null, Cancellation)).IsSuccess);
        Result unknown = await handler.HandleAsync(
            "TEST", callback with { EventId = "event-2", Reference = "other" }, null, Cancellation);

        Assert.Equal(PaymentErrors.NotFound, unknown.Error);
        Assert.Single(_store.Callbacks);
        Assert.Single(Finished());
        Assert.Equal(TransitionSource.Callback, _store.Payments[0].Transitions[^1].Source);
    }

    [Fact]
    public async Task Cancelling_hides_payments_of_other_applications()
    {
        Guid paymentId = (await CreateAsync(Request)).Value.Value.Id;
        CancelPaymentHandler handler = new(_store, _providers, TimeProvider.System);

        Assert.Equal(
            PaymentErrors.NotFound, (await handler.HandleAsync(paymentId, Guid.NewGuid(), null, Cancellation)).Error);
        Result<PaymentView> cancelled = await handler.HandleAsync(paymentId, Request.ApplicationId, null, Cancellation);

        Assert.Equal("CANCELLED", cancelled.Value.Status);
        Assert.Equal("CANCELLED", Assert.Single(Finished()).Status);
    }

    [Fact]
    public async Task A_refund_needs_the_capability_and_leaves_the_rest_refundable()
    {
        await CreateAsync(Request);
        PaymentWork work = await BeginAsync();
        await RecordAsync(work, new ProviderResult(ProviderOutcome.Succeeded, "REF", Request.Amount));
        CreateRefundHandler handler = new(_store, _providers, new PaymentOptions(), TimeProvider.System);
        CreateRefund partial = new(
            work.PaymentId, Request.ApplicationId, "refund-1", 5000, "Returned", new Actor("a", "b"), null);

        _providers.Capabilities = new ProviderCapabilities(StatusQuery: true);
        Assert.Equal(PaymentErrors.RefundNotSupported, (await handler.HandleAsync(partial, Cancellation)).Error);
        _providers.Capabilities = new ProviderCapabilities(StatusQuery: true, FullRefund: true);
        Assert.Equal(PaymentErrors.PartialRefundNotSupported, (await handler.HandleAsync(partial, Cancellation)).Error);
        _providers.Capabilities = new ProviderCapabilities(StatusQuery: true, FullRefund: true, PartialRefund: true);
        Assert.False((await handler.HandleAsync(partial, Cancellation)).Value.IsReplay);
        Assert.True((await handler.HandleAsync(partial, Cancellation)).Value.IsReplay);
        Assert.Equal(
            PaymentErrors.KeyReused, (await handler.HandleAsync(partial with { Amount = 1 }, Cancellation)).Error);
        CreateRefund rest = partial with { IdempotencyKey = "refund-2", Amount = null };
        Assert.Equal(10000, (await handler.HandleAsync(rest, Cancellation)).Value.Value.Amount);

        Assert.Equal(2, _store.Refunds.Count);
        Assert.Equal(2, _store.Events.OfType<AdministrativeActionPerformed>().Count());
    }

    [Fact]
    public async Task A_payment_that_expires_unsubmitted_is_announced()
    {
        await CreateAsync(Request);

        await new BeginPaymentWorkHandler(_store, new PaymentOptions(), new LaterTime(TimeSpan.FromHours(1)))
            .HandleAsync(null, Cancellation);

        Assert.Equal("EXPIRED", Assert.Single(Finished()).Status);
    }

    [Fact]
    public async Task A_review_closes_only_after_the_payment_has_finished()
    {
        await CreateAsync(Request);
        PaymentWork work = await BeginAsync();
        await RecordAsync(work, new ProviderResult(ProviderOutcome.Succeeded, "REF", new Money(1, Currency.Mzn)));
        CloseReviewHandler handler = new(_store, TimeProvider.System);
        CloseReview request = new(_store.Payments[0].Reviews[0].Id, "Refunded by hand", new Actor("a", "b"));

        Result early = await handler.HandleAsync(request, Cancellation);
        await RecordAsync(work, new ProviderResult(ProviderOutcome.Failed));
        Result unexplained = await handler.HandleAsync(request with { Resolution = " " }, Cancellation);
        Result closed = await handler.HandleAsync(request, Cancellation);
        Result again = await handler.HandleAsync(request, Cancellation);

        Assert.Equal(PaymentErrors.PaymentNotFinished, early.Error);
        Assert.Equal(PaymentErrors.InvalidResolution, unexplained.Error);
        Assert.True(closed.IsSuccess);
        Assert.Equal(PaymentErrors.ReviewNotFound, again.Error);
        Assert.Equal("Refunded by hand", _store.Payments[0].Reviews[0].Resolution);
        Assert.Equal("payment-review.closed", Assert.Single(_store.Events.OfType<AdministrativeActionPerformed>()).Action);
    }

    private async Task<PaymentWork> BeginAsync() =>
        (await new BeginPaymentWorkHandler(_store, new PaymentOptions(), TimeProvider.System)
            .HandleAsync(null, Cancellation))!;

    private Task<SaveOutcome> RecordAsync(PaymentWork work, ProviderResult result) =>
        new RecordProviderResultHandler(_store, TimeProvider.System).HandleAsync(work, result, null, Cancellation);

    private Task<Result<IdempotentAnswer<PaymentView>>> CreateAsync(CreatePayment request) =>
        new CreatePaymentHandler(
            _store,
            new PaymentFactory(_store, _providers, _providers, _rules, new PaymentOptions()),
            new PaymentOptions(),
            TimeProvider.System).HandleAsync(request, Cancellation);

    private List<PaymentFinished> Finished() => [.. _store.Events.OfType<PaymentFinished>()];
}
