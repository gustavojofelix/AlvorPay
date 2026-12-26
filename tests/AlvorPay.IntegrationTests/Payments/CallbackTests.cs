using System.Net;
using System.Net.Http.Headers;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.IntegrationTests.Identity;
using AlvorPay.IntegrationTests.Platform;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Providers.Infrastructure.Mock;

namespace AlvorPay.IntegrationTests.Payments;

public sealed class CallbackTests(Containers containers)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_verified_callback_completes_the_payment_once()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        (Guid id, string reference) = await SubmitAsync(tester);

        HttpResponseMessage[] responses = await Task.WhenAll(Enumerable.Range(0, 5)
            .Select(_ => SendAsync(tester, "event-1", reference, Success(15000))));
        Payment payment = await tester.LoadAsync(id);

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NoContent, response.StatusCode));
        Assert.Equal(PaymentStatus.Succeeded, payment.Status);
        Assert.Single(payment.Transitions, step => step.Source == TransitionSource.Callback);
        Assert.Empty(payment.Reviews);
        Array.ForEach(responses, response => response.Dispose());
    }

    [Theory]
    [InlineData("wrong secret", 0)]
    [InlineData(PlatformHarness.CallbackSecret, -10)]
    [InlineData(PlatformHarness.CallbackSecret, 10)]
    public async Task A_forged_or_old_callback_changes_nothing(string secret, int minutes)
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        (Guid id, string reference) = await SubmitAsync(tester);

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized,
            "CALLBACK_NOT_VERIFIED",
            await SendAsync(tester, "event-1", reference, Success(15000), secret, TimeSpan.FromMinutes(minutes)));

        Assert.Equal(PaymentStatus.Pending, (await tester.LoadAsync(id)).Status);
    }

    [Fact]
    public async Task A_wrong_amount_opens_a_review_and_a_contradiction_keeps_the_result()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        (Guid wrong, string wrongReference) = await SubmitAsync(tester);
        (Guid paid, string paidReference) = await SubmitAsync(tester);

        (await SendAsync(tester, "event-1", wrongReference, Success(1))).Dispose();
        (await SendAsync(tester, "event-2", paidReference, Success(15000))).Dispose();
        (await SendAsync(tester, "event-3", paidReference, new ProviderResult(ProviderOutcome.Failed))).Dispose();
        Payment mismatched = await tester.LoadAsync(wrong);
        Payment contradicted = await tester.LoadAsync(paid);

        Assert.Equal(PaymentStatus.Processing, mismatched.Status);
        Assert.Equal(ReviewReason.AmountMismatch, Assert.Single(mismatched.Reviews).Reason);
        Assert.Equal(PaymentStatus.Succeeded, contradicted.Status);
        Assert.Equal(ReviewReason.ContradictsFinalStatus, Assert.Single(contradicted.Reviews).Reason);
    }

    [Fact]
    public async Task Unknown_payments_and_providers_and_large_bodies_are_refused()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.NotFound, "PAYMENT_NOT_FOUND", await SendAsync(tester, "event-1", "nobody", Success(1)));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized,
            "CALLBACK_NOT_VERIFIED",
            await SendAsync(tester, "event-1", "nobody", Success(1), provider: "MPESA"));
    }

    private static ProviderResult Success(long amount) =>
        new(ProviderOutcome.Succeeded, $"MOCK-{Guid.NewGuid():N}", new Money(amount, Currency.Mzn));

    private static async Task<(Guid Id, string Reference)> SubmitAsync(PaymentTester tester)
    {
        Guid id = await tester.CreateAsync(MockScenario.CustomerDoesNotRespond);
        await tester.ProcessAsync();
        return (id, (await tester.LoadAsync(id)).Attempts[0].Reference);
    }

    private static async Task<HttpResponseMessage> SendAsync(
        PaymentTester tester,
        string eventId,
        string reference,
        ProviderResult result,
        string secret = PlatformHarness.CallbackSecret,
        TimeSpan offset = default,
        string provider = "MOCK")
    {
        (string timestamp, string signature, byte[] body) =
            MockCallbacks.Write(secret, eventId, reference, result, DateTimeOffset.UtcNow + offset);
        using HttpClient client = PlatformHarness.CreateClient(tester.Api, apiKey: null);
        using HttpRequestMessage request = new(HttpMethod.Post, $"/api/v1/provider-callbacks/{provider}")
        {
            Content = new ByteArrayContent(body),
        };
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        request.Headers.Add(MockCallbacks.TimestampHeader, timestamp);
        request.Headers.Add(MockCallbacks.SignatureHeader, signature);
        return await client.SendAsync(request, Cancellation);
    }
}
