using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AlvorPay.IntegrationTests.Identity;
using AlvorPay.IntegrationTests.Payments;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.IntegrationTests.Webhooks;
using AlvorPay.Modules.Providers.Infrastructure.Mock;

namespace AlvorPay.IntegrationTests.Platform;

/// <summary>
/// The whole journey of a merchant through the public API, with the real worker, PostgreSQL and RabbitMQ.
/// The portals use the same requests.
/// </summary>
public sealed class AcceptanceTests(Containers containers)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_merchant_goes_from_registration_to_a_refund_and_everyone_sees_it()
    {
        await using PortalTester tester = await PortalTester.StartAsync(containers);
        await using WebhookReceiver receiver = await WebhookReceiver.StartAsync();
        PortalUser staff = await tester.AddStaffAsync("staff@alvor.test", "ADMINISTRATOR");

        // Staff create the merchant, and its owner signs in.
        Guid merchantId = await CreateAsync(staff, "admin/merchants", new { Name = "Loja" });
        foreach (string method in new[] { "MPESA", "EMOLA" })
        {
            await DoneAsync(staff.PutAsync(
                $"admin/merchants/{merchantId}/payment-methods/{method}", new { IsEnabled = true }));
        }

        await CreateAsync(staff, $"admin/merchants/{merchantId}/owners", new { Name = "Ana", Email = "ana@loja.test" });
        PortalUser owner = await tester.JoinAsync("ana@loja.test");
        string own = $"portal/merchants/{merchantId}";

        // Only now, because the worker would send the invitation to a mail server that does not exist.
        await tester.Harness.StartWorkerAsync();

        // The merchant prepares its application.
        Guid applicationId = await CreateAsync(owner, $"{own}/applications", new { Name = "Loja online" });
        JsonElement key = await PortalUser.ReadAsync(await owner.PostAsync($"{own}/applications/{applicationId}/keys"));
        JsonElement webhook = await PortalUser.ReadAsync(await owner.PostAsync($"{own}/webhooks", new
        {
            ApplicationId = applicationId,
            receiver.Url,
            Events = new[] { "payment.succeeded", "payment.failed", "refund.succeeded" },
        }));

        // Its server collects a payment, and others that fail or stay open.
        using HttpClient server = PlatformHarness.CreateClient(tester.Api, key.GetProperty("key").GetString());
        Guid paid = await PayAsync(server, MockScenario.Success);
        Guid failed = await PayAsync(server, MockScenario.InsufficientFunds);
        Guid unclear = await PayAsync(server, MockScenario.NeverKnown);
        await WaitForStatusAsync(owner, $"{own}/payments/{paid}", "SUCCEEDED");
        await WaitForStatusAsync(owner, $"{own}/payments/{failed}", "FAILED");
        await WaitForStatusAsync(owner, $"{own}/payments/{unclear}", "PROCESSING");
        ReceivedWebhook announced = await WaitForWebhookAsync(receiver, "payment.succeeded");
        AssertSigned(announced, webhook.GetProperty("secret").GetString()!);
        await WaitForWebhookAsync(receiver, "payment.failed");

        // The merchant gives a part back.
        using HttpResponseMessage requested = await PaymentTester.PostAsync(
            owner.Client, $"{own}/payments/{paid}/refunds", new { Amount = 5000, Reason = "Out of stock" }, "refund-1");
        Guid refundId = (await PortalUser.ReadAsync(requested)).GetProperty("id").GetGuid();
        await WaitAsync(async () => (await owner.GetAsync($"{own}/refunds")).GetProperty("items").EnumerateArray()
            .Any(row => row.GetProperty("id").GetGuid() == refundId
                && row.GetProperty("status").GetString() == "SUCCEEDED"));
        AssertSigned(
            await WaitForWebhookAsync(receiver, "refund.succeeded"), webhook.GetProperty("secret").GetString()!);

        // Everyone sees the same figures.
        JsonElement seenByOwner = await owner.GetAsync($"{own}/payments/{paid}");
        JsonElement seenByStaff = await staff.GetAsync($"admin/payments/{paid}");
        JsonElement overview = await staff.GetAsync("admin/dashboard/payments");
        string today = DateTimeOffset.UtcNow.AddHours(2).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        JsonElement report = await owner.GetAsync($"{own}/reports/payments?from={today}&to={today}");
        Assert.Equal(5000, seenByOwner.GetProperty("refundedAmount").GetInt64());
        Assert.Equal("Loja", seenByStaff.GetProperty("merchantName").GetString());
        Assert.Equal(15000, overview.GetProperty("collected").GetProperty("amount").GetInt64());
        Assert.Equal(5000, overview.GetProperty("refunded").GetProperty("amount").GetInt64());
        Assert.Equal(15000, report.GetProperty("collected").GetProperty("amount").GetInt64());
        Assert.Equal(1, report.GetProperty("counts").GetProperty("FAILED").GetInt64());

        // Every change was recorded.
        string[] expected =
        [
            "merchant.registered", "application.registered", "credential.issued", "webhook.registered",
        ];
        await WaitAsync(async () => !expected.Except(
            (await staff.GetAsync($"admin/audit-entries?merchantId={merchantId}&limit=100")).GetProperty("items")
                .EnumerateArray().Select(entry => entry.GetProperty("action").GetString()!)).Any());

        // Reconciliation finds the payment and the refund in the simulated statement.
        JsonElement batch = await PortalUser.ReadAsync(
            await staff.PostAsync("admin/reconciliation/batches", new { Provider = "MOCK", Day = today }));
        string batchPath = $"admin/reconciliation/batches/{batch.GetProperty("id").GetGuid()}";
        await WaitAsync(async () => (await staff.GetAsync(batchPath)).GetProperty("batch").GetProperty("status")
            .GetString() != "PENDING");
        JsonElement reconciled = (await staff.GetAsync(batchPath)).GetProperty("batch");
        Assert.True(reconciled.GetProperty("isSimulated").GetBoolean());
        Assert.Equal("COMPLETED", reconciled.GetProperty("status").GetString());
        Assert.Contains(
            (await staff.GetAsync($"admin/reconciliation/items?batchId={batch.GetProperty("id").GetGuid()}&limit=100"))
                .GetProperty("items").EnumerateArray(),
            row => row.GetProperty("paymentId").ValueKind == JsonValueKind.String
                && row.GetProperty("paymentId").GetGuid() == paid
                && row.GetProperty("finding").GetString() == "MATCHED");
    }

    [Fact]
    public async Task Everyone_can_ask_whether_payments_are_simulated()
    {
        await using PortalTester tester = await PortalTester.StartAsync(containers);
        PortalUser visitor = tester.OpenBrowser("nobody@example.com");

        JsonElement environment = await visitor.GetAsync("environment");

        Assert.True(environment.GetProperty("simulatesPayments").GetBoolean());
    }

    private static async Task<Guid> CreateAsync(PortalUser user, string path, object body)
    {
        JsonElement created = await PortalUser.ReadAsync(await user.PostAsync(path, body));
        return (created.TryGetProperty("id", out JsonElement id) ? id : created.GetProperty("userId")).GetGuid();
    }

    private static async Task DoneAsync(Task<HttpResponseMessage> request)
    {
        using HttpResponseMessage response = await request;
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    private static async Task<Guid> PayAsync(HttpClient server, MockScenario scenario)
    {
        using HttpResponseMessage response =
            await PaymentTester.PostAsync(server, PaymentTester.Body(scenario), Guid.NewGuid().ToString());
        return (await PortalUser.ReadAsync(response)).GetProperty("id").GetGuid();
    }

    private static Task WaitForStatusAsync(PortalUser user, string path, string status) =>
        WaitAsync(async () => (await user.GetAsync(path)).GetProperty("status").GetString() == status);

    private static async Task<ReceivedWebhook> WaitForWebhookAsync(WebhookReceiver receiver, string type)
    {
        ReceivedWebhook? found = null;
        await WaitAsync(() => Task.FromResult((found = receiver.Received.FirstOrDefault(webhook =>
            JsonDocument.Parse(webhook.Body).RootElement.GetProperty("type").GetString() == type)) is not null));
        return found!;
    }

    private static void AssertSigned(ReceivedWebhook webhook, string secret)
    {
        byte[] hash = HMACSHA256.HashData(
            Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes($"{webhook.Timestamp}.{webhook.Body}"));
        Assert.Contains(Convert.ToHexStringLower(hash), webhook.Signature, StringComparison.Ordinal);
    }

    private static async Task WaitAsync(Func<Task<bool>> condition)
    {
        using CancellationTokenSource limit = CancellationTokenSource.CreateLinkedTokenSource(Cancellation);
        limit.CancelAfter(TimeSpan.FromSeconds(30));
        while (!await condition())
        {
            await Task.Delay(TimeSpan.FromMilliseconds(200), limit.Token);
        }
    }
}
