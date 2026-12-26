using System.Net;
using System.Text.Json;
using AlvorPay.IntegrationTests.Identity;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Infrastructure.Mock;

namespace AlvorPay.IntegrationTests.Payments;

public sealed class CancellationTests(Containers containers)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task An_unsent_payment_is_cancelled_and_never_submitted()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreateAsync();

        JsonElement cancelled = await PortalUser.ReadAsync(await CancelAsync(tester, id));
        await tester.ProcessAsync();
        JsonElement events = await PortalUser.ReadAsync(
            await tester.Client.GetAsync($"/api/v1/payments/{id}/events", Cancellation));

        Assert.Equal("CANCELLED", cancelled.GetProperty("status").GetString());
        Assert.Empty(tester.Provider.Submissions);
        Assert.Equal(
            ["CREATED", "PENDING", "CANCELLED"],
            events.EnumerateArray().Select(change => change.GetProperty("status").GetString()));
    }

    [Fact]
    public async Task A_payment_that_waits_for_the_customer_is_cancelled_by_the_provider()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreateAsync(MockScenario.CustomerDoesNotRespond);
        await tester.ProcessAsync();

        JsonElement requested = await PortalUser.ReadAsync(await CancelAsync(tester, id));
        await tester.ProcessAsync();
        Payment payment = await tester.LoadAsync(id);

        Assert.Equal("PENDING", requested.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, requested.GetProperty("cancelRequestedAt").ValueKind);
        Assert.Equal(PaymentStatus.Cancelled, payment.Status);
        Assert.Equal(
            TransitionSource.Cancellation, payment.Transitions.Single(step => step.ToStatus.IsFinal()).Source);
    }

    [Fact]
    public async Task A_finished_payment_cannot_be_cancelled()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreatePaidAsync();

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.UnprocessableEntity, "PAYMENT_NOT_CANCELLABLE", await CancelAsync(tester, id));
    }

    private static Task<HttpResponseMessage> CancelAsync(PaymentTester tester, Guid id) =>
        tester.Client.PostAsync($"/api/v1/payments/{id}/cancellation", content: null, Cancellation);
}
