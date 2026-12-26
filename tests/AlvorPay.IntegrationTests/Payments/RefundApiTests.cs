using System.Net;
using System.Text.Json;
using AlvorPay.IntegrationTests.Identity;
using AlvorPay.IntegrationTests.Platform;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Processing;
using AlvorPay.Modules.Providers.Infrastructure.Mock;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.IntegrationTests.Payments;

public sealed class RefundApiTests(Containers containers)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_payment_can_be_refunded_in_parts_until_nothing_is_left()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreatePaidAsync();

        JsonElement first = await PortalUser.ReadAsync(await RefundAsync(tester, id, 5000, "r-1"));
        JsonElement repeated = await PortalUser.ReadAsync(await RefundAsync(tester, id, 5000, "r-1"));
        await RefusedAsync(HttpStatusCode.UnprocessableEntity, "REFUND_TOO_LARGE", await RefundAsync(tester, id, 10001, "r-2"));
        JsonElement rest = await PortalUser.ReadAsync(await RefundAsync(tester, id, null, "r-3"));
        await RefusedAsync(HttpStatusCode.UnprocessableEntity, "REFUND_TOO_LARGE", await RefundAsync(tester, id, null, "r-4"));
        await tester.ProcessRefundsAsync();
        Payment payment = await tester.LoadAsync(id);
        JsonElement refund = await GetAsync(tester, $"refunds/{first.GetProperty("id").GetGuid()}");

        Assert.Equal("PENDING", first.GetProperty("status").GetString());
        Assert.Equal(first.GetProperty("id").GetGuid(), repeated.GetProperty("id").GetGuid());
        Assert.Equal(10000, rest.GetProperty("amount").GetInt64());
        Assert.Equal("SUCCEEDED", refund.GetProperty("status").GetString());
        Assert.Equal(2, (await GetAsync(tester, $"payments/{id}/refunds")).GetArrayLength());
        Assert.Equal((15000, 15000), (payment.ReservedRefundMinorUnits, payment.RefundedMinorUnits));
        Assert.Equal(PaymentStatus.Succeeded, payment.Status);
        Assert.Equal(2, tester.Provider.RefundSubmissions.Count);
    }

    [Fact]
    public async Task Simultaneous_refunds_never_give_back_more_than_was_collected()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreatePaidAsync();

        HttpResponseMessage[] responses = await Task.WhenAll(Enumerable.Range(0, 10)
            .Select(index => RefundAsync(tester, id, 4000, $"r-{index}")));
        await tester.ProcessRefundsAsync();
        Payment payment = await tester.LoadAsync(id);

        Assert.Equal(3, responses.Count(response => response.StatusCode == HttpStatusCode.Created));
        Assert.Equal(12000, payment.RefundedMinorUnits);
        Assert.Equal(3, tester.Provider.RefundSubmissions.Count);
        Array.ForEach(responses, response => response.Dispose());
    }

    [Theory]
    [InlineData(MockRefundScenario.Refused, "FAILED", "FAILED", 0)]
    [InlineData(MockRefundScenario.AcceptedThenSuccess, "PROCESSING", "SUCCEEDED", 0)]
    [InlineData(MockRefundScenario.LostAnswer, "PROCESSING", "SUCCEEDED", 0)]
    [InlineData(MockRefundScenario.NeverKnown, "PROCESSING", "PROCESSING", 0)]
    [InlineData(MockRefundScenario.WrongAmount, "PROCESSING", "PROCESSING", 1)]
    public async Task Each_provider_behaviour_leads_to_the_right_refund_status(
        MockRefundScenario scenario,
        string afterSubmission,
        string afterCheck,
        int reviews)
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreatePaidAsync();
        long amount = 5000 + (int)scenario;
        await PortalUser.ReadAsync(await RefundAsync(tester, id, amount, "r-1"));

        await tester.ProcessRefundsAsync();
        string? submitted = await GetStatusAsync(tester, id);
        tester.Harness.Time.Advance(TimeSpan.FromHours(2));
        await tester.ProcessRefundsAsync();
        Payment payment = await tester.LoadAsync(id);

        Assert.Equal(afterSubmission, submitted);
        Assert.Equal(afterCheck, await GetStatusAsync(tester, id));
        Assert.Single(tester.Provider.RefundSubmissions);
        Assert.Equal(reviews, payment.Reviews.Count);
        Assert.Equal(afterCheck == "FAILED" ? 0 : amount, payment.ReservedRefundMinorUnits);
        Assert.Equal(afterCheck == "SUCCEEDED" ? amount : 0, payment.RefundedMinorUnits);
    }

    [Fact]
    public async Task A_crash_while_refunding_never_submits_again()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreatePaidAsync();
        await PortalUser.ReadAsync(await RefundAsync(tester, id, 5000, "r-1"));
        await tester.Harness.Services.GetRequiredService<RefundProcessor>().BeginAsync(Cancellation);

        tester.Harness.Time.Advance(TimeSpan.FromHours(2));
        await tester.ProcessRefundsAsync();

        Assert.Empty(tester.Provider.RefundSubmissions);
        Assert.Equal("FAILED", await GetStatusAsync(tester, id));
    }

    [Fact]
    public async Task Refunds_need_a_succeeded_payment_a_reason_and_the_right_application()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid unpaid = await tester.CreateAsync();
        TestMerchant stranger = await tester.Harness.CreateMerchantAsync("Stranger");
        using HttpClient strangerClient = PlatformHarness.CreateClient(tester.Api, stranger.Credential.Key);
        object body = new { amount = 1, reason = "Theft" };

        await RefusedAsync(
            HttpStatusCode.UnprocessableEntity, "PAYMENT_NOT_REFUNDABLE", await RefundAsync(tester, unpaid, 100, "r-1"));
        await RefusedAsync(HttpStatusCode.BadRequest, "VALIDATION_FAILED", await RefundAsync(tester, unpaid, 0, "r-1"));
        await RefusedAsync(HttpStatusCode.BadRequest, "VALIDATION_FAILED", await PaymentTester.PostAsync(
            tester.Client, $"payments/{unpaid}/refunds", new { amount = 1 }, "r-1"));
        await RefusedAsync(HttpStatusCode.NotFound, "PAYMENT_NOT_FOUND", await PaymentTester.PostAsync(
            strangerClient, $"payments/{unpaid}/refunds", body, "r-1"));
    }

    private static Task<HttpResponseMessage> RefundAsync(PaymentTester tester, Guid id, long? amount, string key) =>
        PaymentTester.PostAsync(tester.Client, $"payments/{id}/refunds", new { amount, reason = "Returned goods" }, key);

    private static async Task<JsonElement> GetAsync(PaymentTester tester, string path) =>
        await PortalUser.ReadAsync(await tester.Client.GetAsync($"/api/v1/{path}", Cancellation));

    private static async Task<string?> GetStatusAsync(PaymentTester tester, Guid paymentId) =>
        (await GetAsync(tester, $"payments/{paymentId}/refunds"))[0].GetProperty("status").GetString();

    private static Task RefusedAsync(HttpStatusCode status, string code, HttpResponseMessage response) =>
        PortalUser.AssertRefusedAsync(status, code, response);
}
