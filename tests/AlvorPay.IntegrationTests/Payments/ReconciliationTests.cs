using System.Net;
using System.Text.Json;
using AlvorPay.BuildingBlocks.Domain.Time;
using AlvorPay.IntegrationTests.Identity;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Providers.Infrastructure.Mock;
using AlvorPay.Modules.Reconciliation.Infrastructure.Processing;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.IntegrationTests.Payments;

/// <summary>Payments and refunds compared with the statement of the mock provider, whose money never existed.</summary>
public sealed class ReconciliationTests(Containers containers)
{
    private const string Batches = "admin/reconciliation/batches";

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Every_kind_of_discrepancy_is_found()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        PortalUser staff = await PortalTester.On(tester.Harness, tester.Api)
            .AddStaffAsync("finance@alvor.test", "FINANCE");
        MockScenario[] scenarios =
        [
            MockScenario.Success, MockScenario.InsufficientFunds, MockScenario.MissingInStatement,
            MockScenario.RepeatedInStatement, MockScenario.WrongAmountInStatement,
            MockScenario.WrongReferenceInStatement, MockScenario.NeverKnown,
        ];
        foreach (MockScenario scenario in scenarios)
        {
            await tester.CreateAsync(scenario);
        }

        Guid refunded = await tester.CreateAsync();
        await tester.ProcessAsync();
        using HttpResponseMessage refund = await PaymentTester.PostAsync(
            tester.Client, $"payments/{refunded}/refunds", new { amount = 5000, reason = "Returned" }, "refund-1");
        refund.EnsureSuccessStatusCode();
        await tester.ProcessRefundsAsync();

        JsonElement batch = await CompareAsync(tester, staff);
        JsonElement details = await staff.GetAsync($"{Batches}/{batch.GetProperty("id").GetGuid()}");

        Assert.True(details.GetProperty("batch").GetProperty("isSimulated").GetBoolean());
        Assert.Equal("COMPLETED", details.GetProperty("batch").GetProperty("status").GetString());
        Assert.Equal(
            [
                "COLLECTION AMOUNT_MISMATCH 1", "COLLECTION DUPLICATE 1", "COLLECTION MATCHED 3",
                "COLLECTION MISSING_AT_PROVIDER 2", "COLLECTION STATUS_MISMATCH 1", "COLLECTION UNEXPECTED 1",
                "REFUND MATCHED 1",
            ],
            details.GetProperty("totals").EnumerateArray().Select(total =>
                $"{total.GetProperty("kind")} {total.GetProperty("finding")} {total.GetProperty("count")}").Order());
        Assert.Equal(
            6, (await staff.GetAsync("admin/dashboard/reconciliation")).GetProperty("openDiscrepancies").GetInt64());
    }

    [Fact]
    public async Task An_explanation_is_kept_when_the_day_is_compared_again()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        PortalUser staff = await PortalTester.On(tester.Harness, tester.Api)
            .AddStaffAsync("finance@alvor.test", "FINANCE");
        await tester.CreateAsync(MockScenario.MissingInStatement);
        await tester.ProcessAsync();
        JsonElement first = await CompareAsync(tester, staff);
        JsonElement item = Assert.Single(
            (await staff.GetAsync("admin/reconciliation/items?openOnly=true")).GetProperty("items").EnumerateArray());
        string resolution = $"admin/reconciliation/items/{item.GetProperty("id").GetGuid()}/resolution";

        using HttpResponseMessage resolved =
            await staff.PostAsync(resolution, new { resolution = "The partner confirmed it by email." });
        using HttpResponseMessage twice = await staff.PostAsync(resolution, new { resolution = "Again" });
        await CompareAsync(tester, staff);
        JsonElement open = await staff.GetAsync("admin/reconciliation/items?openOnly=true");
        JsonElement earlier = await staff.GetAsync($"{Batches}/{first.GetProperty("id").GetGuid()}");
        JsonElement all = await staff.GetAsync("admin/reconciliation/items");

        Assert.Equal(HttpStatusCode.NoContent, resolved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(0, open.GetProperty("items").GetArrayLength());
        Assert.Equal("SUPERSEDED", earlier.GetProperty("batch").GetProperty("status").GetString());
        Assert.All(all.GetProperty("items").EnumerateArray(), row => Assert.Equal(
            "The partner confirmed it by email.", row.GetProperty("resolution").GetString()));
    }

    [Fact]
    public async Task A_day_is_compared_once_at_a_time_and_only_by_finance()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        PortalTester portal = PortalTester.On(tester.Harness, tester.Api);
        PortalUser finance = await portal.AddStaffAsync("finance@alvor.test", "FINANCE");
        PortalUser support = await portal.AddStaffAsync("support@alvor.test", "SUPPORT");
        object yesterday = Request(-1);

        using HttpResponseMessage first = await finance.PostAsync(Batches, yesterday);
        using HttpResponseMessage second = await finance.PostAsync(Batches, yesterday);
        using HttpResponseMessage tomorrow = await finance.PostAsync(Batches, Request(1));
        using HttpResponseMessage unknown =
            await finance.PostAsync(Batches, new { Provider = "MPESA", Day = "2026-01-01" });
        using HttpResponseMessage forbidden = await support.PostAsync(Batches, yesterday);

        Assert.Equal(HttpStatusCode.Accepted, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, tomorrow.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private static object Request(int days) => new
    {
        Provider = MockPaymentProvider.ProviderCode,
        Day = MozambicanDay.Of(DateTimeOffset.UtcNow).AddDays(days).ToString("yyyy-MM-dd"),
    };

    private static async Task<JsonElement> CompareAsync(PaymentTester tester, PortalUser staff)
    {
        JsonElement batch = await PortalUser.ReadAsync(await staff.PostAsync(Batches, Request(0)));

        // The API uses the real clock, which can be slightly ahead of what the worker has seen.
        tester.Harness.Time.Advance(TimeSpan.FromSeconds(1));
        Assert.True(await tester.Harness.Services.GetRequiredService<ReconciliationProcessor>()
            .ProcessNextAsync(Cancellation));
        return batch;
    }
}
