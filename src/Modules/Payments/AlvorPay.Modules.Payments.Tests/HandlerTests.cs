using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Creation;
using AlvorPay.Modules.Payments.Application.Processing;
using AlvorPay.Modules.Payments.Application.Reviews;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Tests;

public sealed class HandlerTests
{
    private static readonly CreatePayment Request = new(
        Guid.NewGuid(), Guid.NewGuid(), CanStartPayments: true, "key-1", "ORDER-1",
        new Money(15000, Currency.Mzn), PaymentMethod.Mpesa, "258841234567", TraceId: null);

    private readonly FakePaymentStore _store = new();
    private readonly FakeMerchantPaymentMethods _methods = new();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Creating_saves_the_payment_and_its_key_together()
    {
        CreatedPayment created = (await CreateAsync(Request)).Value;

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
        CreatedPayment first = (await CreateAsync(Request)).Value;

        CreatedPayment second = (await CreateAsync(Request with { CanStartPayments = false })).Value;

        Assert.True(second.IsReplay);
        Assert.Equal(first.Payment, second.Payment);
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
        Assert.Equal(
            PaymentErrors.MerchantSuspended, (await CreateAsync(Request with { CanStartPayments = false })).Error);
        Assert.Equal(
            PaymentErrors.MethodNotAvailable, (await CreateAsync(Request with { Method = PaymentMethod.Visa })).Error);
        _methods.IsEnabled = false;
        Assert.Equal(PaymentErrors.MethodNotEnabled, (await CreateAsync(Request)).Error);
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
        Assert.Equal(expected.IsFinal() ? 1 : 0, _store.Events.Count);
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

        PaymentFinished finished = Assert.IsType<PaymentFinished>(Assert.Single(_store.Events));
        Assert.Equal(work.PaymentId, finished.PaymentId);
        Assert.Equal(Request.ApplicationId, finished.ApplicationId);
        Assert.Equal("SUCCEEDED", finished.Status);
    }

    [Fact]
    public async Task A_payment_that_expires_unsubmitted_is_announced()
    {
        await CreateAsync(Request);

        await new BeginPaymentWorkHandler(_store, new PaymentOptions(), new LaterTime(TimeSpan.FromHours(1)))
            .HandleAsync(null, Cancellation);

        Assert.Equal("EXPIRED", Assert.IsType<PaymentFinished>(Assert.Single(_store.Events)).Status);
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

    private Task<Result<CreatedPayment>> CreateAsync(CreatePayment request) =>
        new CreatePaymentHandler(_store, new FakePaymentProviders(), _methods, new PaymentOptions(), TimeProvider.System)
            .HandleAsync(request, Cancellation);
}
