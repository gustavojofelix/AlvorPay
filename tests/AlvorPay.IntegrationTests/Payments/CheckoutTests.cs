using System.Net;
using System.Text.Json;
using AlvorPay.IntegrationTests.Identity;
using AlvorPay.IntegrationTests.Platform;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Providers.Infrastructure.Mock;

namespace AlvorPay.IntegrationTests.Payments;

public sealed class CheckoutTests(Containers containers)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_customer_pays_a_session_without_a_key()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        using HttpClient browser = PlatformHarness.CreateClient(tester.Api, apiKey: null);
        JsonElement created = await CreateAsync(tester);
        Guid id = created.GetProperty("id").GetGuid();

        JsonElement before = await ReadAsync(browser, id);
        JsonElement started = await PortalUser.ReadAsync(await PayAsync(browser, id, MockScenario.Success, "pay-1"));
        await tester.ProcessAsync();
        JsonElement after = await ReadAsync(browser, id);
        JsonElement forMerchant = await PortalUser.ReadAsync(
            await tester.Client.GetAsync($"/api/v1/checkout-sessions/{id}", Cancellation));

        Assert.Equal($"https://checkout.test/c/{id}", created.GetProperty("url").GetString());
        Assert.Equal("Merchant", before.GetProperty("merchantName").GetString());
        Assert.Equal(15000, before.GetProperty("amount").GetProperty("amount").GetInt64());
        Assert.True(before.GetProperty("acceptsPayment").GetBoolean());
        Assert.Equal("PENDING", started.GetProperty("payment").GetProperty("status").GetString());
        Assert.False(started.GetProperty("acceptsPayment").GetBoolean());
        Assert.Equal("SUCCEEDED", after.GetProperty("payment").GetProperty("status").GetString());
        Assert.False(after.GetProperty("acceptsPayment").GetBoolean());
        Assert.Equal("PAID", forMerchant.GetProperty("status").GetString());
        foreach (JsonElement answer in new[] { before, started, after })
        {
            Assert.DoesNotContain("25884", answer.GetRawText(), StringComparison.Ordinal);
            Assert.DoesNotContain("ana@example.com", answer.GetRawText(), StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task Simultaneous_customers_start_one_payment()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        using HttpClient browser = PlatformHarness.CreateClient(tester.Api, apiKey: null);
        Guid id = (await CreateAsync(tester)).GetProperty("id").GetGuid();

        HttpResponseMessage[] responses = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(index => PayAsync(browser, id, MockScenario.Success, $"pay-{index}")));
        await tester.ProcessAsync();

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.OK);
        Assert.Equal(7, responses.Count(response => response.StatusCode == HttpStatusCode.Conflict));
        Assert.Single(tester.Provider.Submissions);
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Conflict, "CHECKOUT_SESSION_PAID", await PayAsync(browser, id, MockScenario.Success, "late"));
        Array.ForEach(responses, response => response.Dispose());
    }

    [Fact]
    public async Task A_customer_can_try_again_after_a_failure()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        using HttpClient browser = PlatformHarness.CreateClient(tester.Api, apiKey: null);
        Guid id = (await CreateAsync(tester)).GetProperty("id").GetGuid();

        await PortalUser.ReadAsync(await PayAsync(browser, id, MockScenario.InsufficientFunds, "pay-1"));
        await tester.ProcessAsync();
        JsonElement failed = await ReadAsync(browser, id);
        await PortalUser.ReadAsync(await PayAsync(browser, id, MockScenario.Success, "pay-2"));
        await tester.ProcessAsync();

        Assert.Equal("INSUFFICIENT_FUNDS", failed.GetProperty("payment").GetProperty("failureReason").GetString());
        Assert.True(failed.GetProperty("acceptsPayment").GetBoolean());
        Assert.Equal("SUCCEEDED", (await ReadAsync(browser, id)).GetProperty("payment").GetProperty("status").GetString());
    }

    [Fact]
    public async Task A_disabled_method_disappears_and_cannot_be_used()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        using HttpClient browser = PlatformHarness.CreateClient(tester.Api, apiKey: null);
        Guid id = (await CreateAsync(tester)).GetProperty("id").GetGuid();
        await tester.Harness.RunAsync("disable-payment-method", tester.Merchant.Id.ToString(), "MPESA");

        JsonElement session = await ReadAsync(browser, id);

        Assert.Equal("EMOLA", Assert.Single(session.GetProperty("methods").EnumerateArray()).GetString());
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.UnprocessableEntity,
            "PAYMENT_METHOD_NOT_ENABLED",
            await PayAsync(browser, id, MockScenario.Success, "pay-1"));
    }

    [Fact]
    public async Task Unknown_sessions_and_those_of_other_merchants_are_not_found()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        TestMerchant stranger = await tester.Harness.CreateMerchantAsync("Stranger");
        using HttpClient strangerClient = PlatformHarness.CreateClient(tester.Api, stranger.Credential.Key);
        using HttpClient browser = PlatformHarness.CreateClient(tester.Api, apiKey: null);
        Guid id = (await CreateAsync(tester)).GetProperty("id").GetGuid();

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.NotFound,
            "CHECKOUT_SESSION_NOT_FOUND",
            await strangerClient.GetAsync($"/api/v1/checkout-sessions/{id}", Cancellation));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.NotFound,
            "CHECKOUT_SESSION_NOT_FOUND",
            await PayAsync(browser, Guid.NewGuid(), MockScenario.Success, "pay-1"));
    }

    private static async Task<JsonElement> CreateAsync(PaymentTester tester) =>
        await PortalUser.ReadAsync(await PaymentTester.PostAsync(
            tester.Client,
            "checkout-sessions",
            new
            {
                merchantReference = "ORDER-1",
                amount = 15000,
                currency = "MZN",
                description = "Two tickets",
                customerEmail = "ana@example.com",
                returnUrl = "https://shop.example/thanks",
                metadata = new Dictionary<string, string> { ["seat"] = "12A" },
            },
            "session-1"));

    private static async Task<JsonElement> ReadAsync(HttpClient browser, Guid id) =>
        await PortalUser.ReadAsync(await browser.GetAsync($"/api/v1/checkout/sessions/{id}", Cancellation));

    private static Task<HttpResponseMessage> PayAsync(HttpClient browser, Guid id, MockScenario scenario, string key) =>
        PaymentTester.PostAsync(
            browser,
            $"checkout/sessions/{id}/payments",
            new { method = "MPESA", customerPhoneNumber = $"258841234{(int)scenario:000}" },
            key);
}
