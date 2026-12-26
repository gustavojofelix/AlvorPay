using System.Net;
using System.Text.Json;
using AlvorPay.BuildingBlocks.Domain.Time;
using AlvorPay.IntegrationTests.Identity;
using AlvorPay.IntegrationTests.Platform;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Billing.Infrastructure.Processing;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.IntegrationTests.Billing;

public sealed class BillingTests(Containers containers)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    private static DateOnly Today => MozambicanDay.Of(DateTimeOffset.UtcNow);

    [Fact]
    public async Task A_subscription_leads_to_an_invoice_that_staff_issue_and_mark_as_paid()
    {
        await using PortalTester tester = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await tester.Harness.CreateMerchantAsync("Shop");
        TestMerchant other = await tester.Harness.CreateMerchantAsync("Other");
        PortalUser staff = await tester.AddStaffAsync("finance@alvor.test", "FINANCE");
        PortalUser finance = await tester.AddMemberAsync(merchant, "finance@shop.test", "FINANCE");
        PortalUser stranger = await tester.AddMemberAsync(other, "finance@other.test", "FINANCE");
        await SubscribeAsync(staff, merchant, Today);
        string own = $"portal/merchants/{merchant.Id}/billing";

        Assert.Equal(1, await RunBillingAsync(tester));
        Assert.Equal(0, await RunBillingAsync(tester));
        Guid id = await GetOnlyInvoiceAsync(staff);
        JsonElement beforeIssue = await finance.GetAsync($"{own}/invoices");
        await SucceedAsync(staff.PostAsync(
            $"admin/billing/invoices/{id}/lines",
            new { description = "Setup", quantity = 2, unitPriceMinorUnits = 333, taxMinorUnits = 1 }));
        await SucceedAsync(staff.PostAsync($"admin/billing/invoices/{id}/issue", new { dueOn = Day(Today) }));
        using HttpResponseMessage tooLate = await staff.PostAsync(
            $"admin/billing/invoices/{id}/lines",
            new { description = "More", quantity = 1, unitPriceMinorUnits = 1, taxMinorUnits = 0 });
        JsonElement seen = await finance.GetAsync($"{own}/invoices/{id}");
        using HttpResponseMessage foreign =
            await stranger.TryGetAsync($"portal/merchants/{other.Id}/billing/invoices/{id}");
        JsonElement unpaid = await staff.GetAsync("admin/dashboard/billing");
        await SucceedAsync(staff.PostAsync($"admin/billing/invoices/{id}/payment", new { note = "BANK-1" }));
        JsonElement after = await staff.GetAsync($"admin/billing/invoices/{id}");

        Assert.Equal(0, beforeIssue.GetProperty("items").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal($"{Today.Year}-000001", seen.GetProperty("invoice").GetProperty("number").GetString());
        Assert.Equal(116667, seen.GetProperty("invoice").GetProperty("totalMinorUnits").GetInt64());
        Assert.Equal(116667, unpaid.GetProperty("unpaidMinorUnits").GetInt64());
        // In any order, because the worker's clock is simulated and the API's is real.
        Assert.Equal(
            ["DRAFT", "ISSUED", "PAID"],
            after.GetProperty("history").EnumerateArray()
                .Select(row => row.GetProperty("status").GetString()).Order());
        Assert.Equal(
            "ACTIVE", (await finance.GetAsync($"{own}/subscription")).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Each_period_is_billed_once_even_by_several_workers_and_never_after_cancellation()
    {
        await using PortalTester tester = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await tester.Harness.CreateMerchantAsync("Shop");
        PortalUser staff = await tester.AddStaffAsync("finance@alvor.test", "FINANCE");
        Guid subscription = await SubscribeAsync(staff, merchant, Today);
        tester.Harness.Time.Advance(TimeSpan.FromDays(62));

        int[] billed = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => RunBillingAsync(tester)));
        await SucceedAsync(staff.PostAsync($"admin/billing/subscriptions/{subscription}/cancellation"));
        tester.Harness.Time.Advance(TimeSpan.FromDays(62));

        Assert.Equal(3, billed.Sum());
        Assert.Equal(0, await RunBillingAsync(tester));
        Assert.Equal(3, (await staff.GetAsync("admin/billing/invoices")).GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task A_merchant_has_one_subscription_and_a_plan_one_code()
    {
        await using PortalTester tester = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await tester.Harness.CreateMerchantAsync("Shop");
        PortalUser staff = await tester.AddStaffAsync("finance@alvor.test", "FINANCE");
        await SubscribeAsync(staff, merchant, Today);
        Guid plan = (await staff.GetAsync("admin/billing/plans"))[0].GetProperty("id").GetGuid();

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Conflict, "PLAN_CODE_TAKEN", await staff.PostAsync("admin/billing/plans", Plan));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Conflict,
            "ALREADY_SUBSCRIBED",
            await staff.PostAsync(
                "admin/billing/subscriptions",
                new { merchantId = merchant.Id, planId = plan, startsOn = Day(Today) }));
    }

    private static object Plan => new
    {
        code = "BASIC",
        name = "Basic",
        interval = "MONTHLY",
        priceMinorUnits = 100000,
        taxMinorUnits = 16000,
    };

    private static string Day(DateOnly day) => day.ToString("yyyy-MM-dd");

    private static async Task<Guid> SubscribeAsync(PortalUser staff, TestMerchant merchant, DateOnly startsOn)
    {
        JsonElement plan = await PortalUser.ReadAsync(await staff.PostAsync("admin/billing/plans", Plan));
        JsonElement subscription = await PortalUser.ReadAsync(await staff.PostAsync(
            "admin/billing/subscriptions",
            new { merchantId = merchant.Id, planId = plan.GetProperty("id").GetGuid(), startsOn = Day(startsOn) }));
        return subscription.GetProperty("id").GetGuid();
    }

    private static async Task<int> RunBillingAsync(PortalTester tester)
    {
        int count = 0;
        while (await tester.Harness.Services.GetRequiredService<BillingProcessor>().ProcessNextAsync(Cancellation))
        {
            count++;
        }

        return count;
    }

    private static async Task<Guid> GetOnlyInvoiceAsync(PortalUser staff) => Assert.Single(
        (await staff.GetAsync("admin/billing/invoices?status=DRAFT")).GetProperty("items").EnumerateArray())
        .GetProperty("invoice").GetProperty("id").GetGuid();

    private static async Task SucceedAsync(Task<HttpResponseMessage> request)
    {
        using HttpResponseMessage response = await request;
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}
