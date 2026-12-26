using System.Net;
using System.Text.Json;
using AlvorPay.BuildingBlocks.Domain.Time;
using AlvorPay.IntegrationTests.Identity;
using AlvorPay.IntegrationTests.Platform;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Providers.Infrastructure.Mock;

namespace AlvorPay.IntegrationTests.Payments;

public sealed class PortalPaymentTests(Containers containers)
{
    [Fact]
    public async Task Members_see_and_refund_only_payments_of_their_merchant()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        PortalTester portal = PortalTester.On(tester.Harness, tester.Api);
        TestMerchant stranger = await tester.Harness.CreateMerchantAsync("Stranger");
        PortalUser owner = await portal.AddMemberAsync(tester.Merchant, "owner@example.com", "OWNER");
        PortalUser outsider = await portal.AddMemberAsync(stranger, "outsider@example.com", "OWNER");
        Guid id = await tester.CreatePaidAsync();
        string home = $"portal/merchants/{tester.Merchant.Id}";
        string elsewhere = $"portal/merchants/{stranger.Id}";

        JsonElement page = await owner.GetAsync($"{home}/payments?status=SUCCEEDED&method=MPESA");
        JsonElement none = await owner.GetAsync($"{home}/payments?status=FAILED");
        JsonElement foreign = await outsider.GetAsync($"{elsewhere}/payments");
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.NotFound, "MERCHANT_NOT_FOUND", await outsider.TryGetAsync($"{home}/payments"));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.NotFound, "PAYMENT_NOT_FOUND", await outsider.TryGetAsync($"{elsewhere}/payments/{id}"));
        owner.Client.DefaultRequestHeaders.Add("Idempotency-Key", "portal-1");
        JsonElement refund = await PortalUser.ReadAsync(
            await owner.PostAsync($"{home}/payments/{id}/refunds", new { reason = "Cancelled order" }));

        Assert.Equal(id, Assert.Single(page.GetProperty("items").EnumerateArray()).GetProperty("id").GetGuid());
        Assert.Equal(0, none.GetProperty("items").GetArrayLength());
        Assert.Equal(0, foreign.GetProperty("items").GetArrayLength());
        Assert.Equal(15000, refund.GetProperty("amount").GetInt64());
        Assert.Equal(1, (await owner.GetAsync($"{home}/refunds")).GetProperty("items").GetArrayLength());
        Assert.Equal(3, (await owner.GetAsync($"{home}/payments/{id}/events")).GetArrayLength());
    }

    [Fact]
    public async Task The_report_adds_up_by_day_method_and_status()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        PortalTester portal = PortalTester.On(tester.Harness, tester.Api);
        PortalUser owner = await portal.AddMemberAsync(tester.Merchant, "owner@example.com", "OWNER");
        await tester.CreateAsync();
        await tester.CreateAsync();
        await tester.CreateAsync(MockScenario.InsufficientFunds);
        await tester.ProcessAsync();
        DateOnly today = MozambicanDay.Of(DateTimeOffset.UtcNow);

        JsonElement report = await owner.GetAsync(
            $"portal/merchants/{tester.Merchant.Id}/reports/payments?from={today.AddDays(-6):yyyy-MM-dd}&to={today:yyyy-MM-dd}");

        Assert.Equal(30000, report.GetProperty("collected").GetProperty("amount").GetInt64());
        Assert.Equal(0, report.GetProperty("previouslyCollected").GetProperty("amount").GetInt64());
        Assert.Equal(2, report.GetProperty("counts").GetProperty("SUCCEEDED").GetInt64());
        Assert.Equal(1, report.GetProperty("counts").GetProperty("FAILED").GetInt64());
        Assert.Equal(0, report.GetProperty("counts").GetProperty("EXPIRED").GetInt64());
        Assert.Equal(7, report.GetProperty("daily").GetArrayLength());
        Assert.Equal(2, report.GetProperty("daily")[6].GetProperty("succeeded").GetInt64());
        Assert.Equal("MPESA", Assert.Single(report.GetProperty("methods").EnumerateArray()).GetProperty("method").GetString());
    }

    [Fact]
    public async Task Staff_see_every_payment_and_close_reviews()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        PortalTester portal = PortalTester.On(tester.Harness, tester.Api);
        PortalUser staff = await portal.AddStaffAsync("staff@example.com", "ADMINISTRATOR");
        Guid id = await tester.CreateAsync(MockScenario.WrongAmount);
        await tester.ProcessAsync();

        JsonElement review = Assert.Single(
            (await staff.GetAsync("admin/reviews")).GetProperty("items").EnumerateArray());
        JsonElement details = await staff.GetAsync($"admin/payments/{id}");
        JsonElement overview = await staff.GetAsync("admin/dashboard/payments");
        JsonElement page = await staff.GetAsync($"admin/payments?merchantId={tester.Merchant.Id}");

        Assert.Equal("AMOUNT_MISMATCH", review.GetProperty("reason").GetString());
        Assert.Equal("Merchant", review.GetProperty("payment").GetProperty("merchantName").GetString());
        Assert.Equal(1, details.GetProperty("reviews").GetArrayLength());
        Assert.Equal("MOCK", details.GetProperty("provider").GetString());
        Assert.Equal(1, overview.GetProperty("openReviews").GetInt64());
        Assert.Equal(1, overview.GetProperty("counts").GetProperty("PROCESSING").GetInt64());
        Assert.Equal(1, page.GetProperty("items").GetArrayLength());
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.UnprocessableEntity,
            "PAYMENT_NOT_FINISHED",
            await staff.PostAsync($"admin/reviews/{review.GetProperty("id").GetGuid()}/closing", new { resolution = "x" }));
    }

    [Fact]
    public async Task Staff_turn_a_provider_off_for_new_payments_only()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        PortalTester portal = PortalTester.On(tester.Harness, tester.Api);
        PortalUser staff = await portal.AddStaffAsync("staff@example.com", "ADMINISTRATOR");
        Guid existing = await tester.CreateAsync();

        await PortalUser.ReadAsync(await staff.PutAsync(
            "admin/providers/MOCK/availability", new { isEnabled = false, note = "Maintenance" }));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.UnprocessableEntity,
            "PAYMENT_METHOD_NOT_AVAILABLE",
            await PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "key-1"));
        await tester.ProcessAsync();
        JsonElement providers = await staff.GetAsync("admin/providers");

        Assert.Equal("Succeeded", (await tester.LoadAsync(existing)).Status.ToString());
        Assert.Equal(
            [("MOCK", "SIMULATION_ONLY", false, "HEALTHY"), ("MPESA", "NOT_IMPLEMENTED", false, "UNKNOWN"),
             ("EMOLA", "NOT_IMPLEMENTED", false, "UNKNOWN"), ("CARDS", "NOT_IMPLEMENTED", false, "UNKNOWN")],
            providers.EnumerateArray().Select(provider => (
                provider.GetProperty("code").GetString()!, provider.GetProperty("readiness").GetString()!,
                provider.GetProperty("isEnabled").GetBoolean(), provider.GetProperty("health").GetString()!)));
    }

    [Fact]
    public async Task Test_payments_exist_only_in_the_sandbox()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        PortalTester portal = PortalTester.On(tester.Harness, tester.Api);
        PortalUser owner = await portal.AddMemberAsync(tester.Merchant, "owner@example.com", "OWNER");
        owner.Client.DefaultRequestHeaders.Add("Idempotency-Key", "test-1");
        Dictionary<string, object?> body = PaymentTester.Body();
        body["applicationId"] = tester.Merchant.ApplicationId;

        JsonElement payment = await PortalUser.ReadAsync(
            await owner.PostAsync($"portal/merchants/{tester.Merchant.Id}/test-payments", body));

        Assert.Equal("PENDING", payment.GetProperty("status").GetString());
    }
}
