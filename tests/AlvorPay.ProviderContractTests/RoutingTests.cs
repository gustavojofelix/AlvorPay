using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Providers.Application;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Providers.Infrastructure.Mock;
using Microsoft.Extensions.Logging.Abstractions;

namespace AlvorPay.ProviderContractTests;

public sealed class RoutingTests
{
    private static readonly PaymentSubmission Submission =
        new("reference", "EMOLA", new Money(100, Currency.Mzn), "258861234000");

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    internal static PaymentProviders Route(IPaymentProvider provider, params (string Method, string Code)[] routes) =>
        new([provider], routes.ToDictionary(route => route.Method, route => route.Code), NullLogger<PaymentProviders>.Instance);

    [Fact]
    public void Methods_without_a_route_are_not_available()
    {
        PaymentProviders providers = Route(new MockPaymentProvider(), ("MPESA", "MOCK"));

        Assert.Equal("MOCK", providers.FindForMethod("MPESA")!.Code);
        Assert.Null(providers.FindForMethod("EMOLA"));
    }

    [Theory]
    [InlineData("MPESA", "OTHER")]
    [InlineData("VISA", "MOCK")]
    public void A_wrong_route_is_refused_at_start_up(string method, string code) =>
        Assert.Throws<InvalidOperationException>(() => Route(new MockPaymentProvider(), (method, code)));

    [Fact]
    public void A_timeout_longer_than_the_limit_is_refused() =>
        Assert.Throws<InvalidOperationException>(
            () => Route(new SlowProvider(IPaymentProviders.MaxTimeout + TimeSpan.FromSeconds(1))));

    [Fact]
    public async Task A_provider_that_does_not_answer_in_time_gives_an_unknown_outcome()
    {
        ProviderResult result = await Route(new SlowProvider(TimeSpan.FromMilliseconds(50)))
            .SubmitAsync("SLOW", Submission, Cancellation);

        Assert.Equal(ProviderOutcome.Unknown, result.Outcome);
    }

    [Fact]
    public async Task Stopping_the_host_is_not_reported_as_an_outcome()
    {
        using CancellationTokenSource stopping = CancellationTokenSource.CreateLinkedTokenSource(Cancellation);
        stopping.CancelAfter(TimeSpan.FromMilliseconds(50));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Route(new SlowProvider(TimeSpan.FromSeconds(30))).SubmitAsync("SLOW", Submission, stopping.Token));
    }

    [Fact]
    public async Task A_disabled_provider_or_one_without_status_queries_gives_an_unknown_outcome()
    {
        PaymentProviders providers = Route(new SlowProvider(TimeSpan.FromSeconds(1)));

        Assert.Equal(ProviderResult.Unknown, await providers.QueryStatusAsync("GONE", "reference", Cancellation));
        Assert.Equal(ProviderResult.Unknown, await providers.QueryStatusAsync("SLOW", "reference", Cancellation));
    }
}
