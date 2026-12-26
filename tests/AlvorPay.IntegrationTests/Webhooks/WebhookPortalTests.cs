using System.Net;
using System.Text.Json;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Inbox;
using AlvorPay.IntegrationTests.Identity;
using AlvorPay.IntegrationTests.Platform;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Webhooks.Application.Delivery;
using AlvorPay.Modules.Webhooks.Domain;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using AlvorPay.Modules.Webhooks.Infrastructure.Processing;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.IntegrationTests.Webhooks;

/// <summary>What developers and Alvor staff do with webhooks in the portal.</summary>
public sealed class WebhookPortalTests(Containers containers)
{
    private const string Url = "https://hooks.merchant.co.mz/alvorpay";

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_developer_manages_a_webhook_from_registration_to_removal()
    {
        await using PortalTester tester = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await tester.Harness.CreateMerchantAsync("Shop");
        PortalUser developer = await tester.AddMemberAsync(merchant, "dev@shop.test", "DEVELOPER");
        string webhooks = $"portal/merchants/{merchant.Id}/webhooks";

        JsonElement created = await PortalUser.ReadAsync(
            await developer.PostAsync(webhooks, new { merchant.ApplicationId, Url }));
        string id = created.GetProperty("endpointId").GetString()!;
        string firstSecret = created.GetProperty("secretId").GetString()!;
        using HttpResponseMessage twice = await developer.PostAsync(webhooks, new { merchant.ApplicationId, Url });
        using HttpResponseMessage onlySecret = await developer.DeleteAsync($"{webhooks}/{id}/secrets/{firstSecret}");
        await PortalUser.ReadAsync(await developer.PostAsync($"{webhooks}/{id}/secrets", new { }));
        using HttpResponseMessage revoked = await developer.DeleteAsync($"{webhooks}/{id}/secrets/{firstSecret}");
        using HttpResponseMessage chosen = await developer.PutAsync(
            $"{webhooks}/{id}/events", new { Events = new[] { "refund.succeeded" } });
        JsonElement listed = Assert.Single(
            (await developer.GetAsync(webhooks)).EnumerateArray());
        using HttpResponseMessage removed = await developer.DeleteAsync($"{webhooks}/{id}");

        Assert.StartsWith("whsec_", created.GetProperty("secret").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, onlySecret.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, revoked.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, chosen.StatusCode);
        Assert.Equal("refund.succeeded", Assert.Single(listed.GetProperty("events").EnumerateArray()).GetString());
        Assert.NotEqual(
            firstSecret, Assert.Single(listed.GetProperty("secrets").EnumerateArray()).GetProperty("id").GetString());
        Assert.DoesNotContain("whsec_", listed.GetRawText(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Empty((await developer.GetAsync(webhooks)).EnumerateArray());
    }

    [Fact]
    public async Task A_paused_webhook_waits_and_then_goes_to_the_new_address()
    {
        await using WebhookTester webhooks = await WebhookTester.StartAsync(containers);
        await using PortalTester tester = PortalTester.On(webhooks.Harness, webhooks.Harness.StartApi());
        await using WebhookReceiver other = await WebhookReceiver.StartAsync();
        PortalUser developer = await tester.AddMemberAsync(webhooks.Merchant, "dev@shop.test", "DEVELOPER");
        PortalUser viewer = await tester.AddMemberAsync(webhooks.Merchant, "viewer@shop.test", "VIEWER");
        PortalUser staff = await tester.AddStaffAsync("staff@alvor.test", "OPERATIONS");
        string webhook = $"portal/merchants/{webhooks.Merchant.Id}/webhooks/{webhooks.EndpointId}";

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Forbidden, "FORBIDDEN", await viewer.PutAsync($"{webhook}/status", new { Status = "PAUSED" }));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.BadRequest, "VALIDATION_FAILED", await developer.PutAsync($"{webhook}/status", new { Status = "OFF" }));
        await PortalUser.ReadAsync(await developer.PutAsync($"{webhook}/status", new { Status = "PAUSED" }));
        await webhooks.FinishPaymentAsync();
        await webhooks.SendLaterAsync();
        JsonElement paused = Assert.Single(
            (await developer.GetAsync($"portal/merchants/{webhooks.Merchant.Id}/webhooks")).EnumerateArray());
        JsonElement overview = await staff.GetAsync("admin/dashboard/webhooks");
        Assert.Equal("PAUSED", paused.GetProperty("status").GetString());
        Assert.Equal(1, overview.GetProperty("pendingDeliveries").GetInt64());
        Assert.Equal(0, overview.GetProperty("mostOverdueSeconds").GetInt64());
        Assert.Empty(webhooks.Receiver.Received);

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.BadRequest,
            "INVALID_WEBHOOK_URL",
            await developer.PutAsync($"{webhook}/address", new { Url = "https://localhost/hooks" }));
        await PortalUser.ReadAsync(await developer.PutAsync($"{webhook}/address", new { other.Url }));
        await PortalUser.ReadAsync(await developer.PutAsync($"{webhook}/status", new { Status = "ACTIVE" }));
        await webhooks.SendAsync();

        Assert.Empty(webhooks.Receiver.Received);
        Assert.Single(other.Received);
    }

    [Fact]
    public async Task A_member_cannot_change_the_webhook_of_another_merchant()
    {
        await using WebhookTester webhooks = await WebhookTester.StartAsync(containers);
        await using PortalTester tester = PortalTester.On(webhooks.Harness, webhooks.Harness.StartApi());
        TestMerchant other = await webhooks.Harness.CreateMerchantAsync("Other");
        PortalUser stranger = await tester.AddMemberAsync(other, "dev@other.test", "OWNER");

        foreach (string change in new[] { "address", "status" })
        {
            await PortalUser.AssertRefusedAsync(
                HttpStatusCode.NotFound,
                "WEBHOOK_NOT_FOUND",
                await stranger.PutAsync(
                    $"portal/merchants/{other.Id}/webhooks/{webhooks.EndpointId}/{change}", new { Url, Status = "PAUSED" }));
        }
    }

    [Theory]
    [InlineData("http://hooks.merchant.co.mz/", "payment.succeeded")]
    [InlineData("https://169.254.169.254/latest", "payment.succeeded")]
    [InlineData("https://localhost/", "payment.succeeded")]
    [InlineData(Url, "payment.unknown")]
    public async Task Unsafe_addresses_and_unknown_events_are_refused(string url, string type)
    {
        await using PortalTester tester = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await tester.Harness.CreateMerchantAsync("Shop");
        PortalUser developer = await tester.AddMemberAsync(merchant, "dev@shop.test", "DEVELOPER");

        using HttpResponseMessage response = await developer.PostAsync(
            $"portal/merchants/{merchant.Id}/webhooks",
            new { merchant.ApplicationId, Url = url, Events = new[] { type } });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Another_merchant_and_a_viewer_get_nowhere()
    {
        await using PortalTester tester = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await tester.Harness.CreateMerchantAsync("Shop");
        TestMerchant other = await tester.Harness.CreateMerchantAsync("Other");
        string[] webhook = await WebhookTester.RegisterAsync(tester.Harness, merchant, Url);
        PortalUser stranger = await tester.AddMemberAsync(other, "dev@other.test", "DEVELOPER");
        PortalUser viewer = await tester.AddMemberAsync(merchant, "viewer@shop.test", "VIEWER");
        string own = $"portal/merchants/{other.Id}/webhooks";

        using HttpResponseMessage foreignApplication =
            await stranger.PostAsync(own, new { merchant.ApplicationId, Url });
        using HttpResponseMessage foreignWebhook = await stranger.DeleteAsync($"{own}/{webhook[0]}");
        using HttpResponseMessage foreignMerchant =
            await stranger.TryGetAsync($"portal/merchants/{merchant.Id}/webhooks");
        using HttpResponseMessage tooLittle = await viewer.TryGetAsync($"portal/merchants/{merchant.Id}/webhooks");

        Assert.Equal(HttpStatusCode.NotFound, foreignApplication.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignWebhook.StatusCode);
        Assert.False(foreignMerchant.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, tooLittle.StatusCode);
    }

    [Fact]
    public async Task A_dead_delivery_is_inspected_and_sent_again_by_the_merchant_and_by_staff()
    {
        await using WebhookTester webhooks = await WebhookTester.StartAsync(containers);
        PortalTester portal = PortalTester.On(webhooks.Harness, webhooks.Harness.StartApi());
        PortalUser developer = await portal.AddMemberAsync(webhooks.Merchant, "dev@shop.test", "DEVELOPER");
        PortalUser staff = await portal.AddStaffAsync("ops@alvor.test", "OPERATIONS");
        webhooks.Receiver.Respond = context =>
        {
            context.Response.StatusCode = 500;
            return Task.CompletedTask;
        };
        PaymentFinished finished = await webhooks.FinishPaymentAsync();
        await GiveUpAsync();
        string own = $"portal/merchants/{webhooks.Merchant.Id}/webhook-deliveries";

        JsonElement listed = Assert.Single((await developer.GetAsync($"{own}?status=DEAD&paymentId={finished.PaymentId}"))
            .GetProperty("items").EnumerateArray());
        JsonElement ofApplication = await developer.GetAsync($"{own}?applicationId={webhooks.Merchant.ApplicationId}");
        JsonElement ofAnother = await developer.GetAsync($"{own}?applicationId={Guid.NewGuid()}");
        string id = listed.GetProperty("id").GetString()!;
        JsonElement details = await developer.GetAsync($"{own}/{id}");
        JsonElement overview = await staff.GetAsync("admin/dashboard/webhooks");
        using HttpResponseMessage again = await developer.PostAsync($"{own}/{id}/retry", new { });
        using HttpResponseMessage tooSoon = await developer.PostAsync($"{own}/{id}/retry", new { });
        await GiveUpAsync();
        JsonElement monitored = Assert.Single((await staff.GetAsync("admin/webhook-deliveries?status=DEAD")).GetProperty("items").EnumerateArray());
        webhooks.Receiver.Respond = _ => Task.CompletedTask;
        using HttpResponseMessage byStaff = await staff.PostAsync($"admin/webhook-deliveries/{id}/retry", new { });
        await webhooks.SendLaterAsync();
        JsonElement after = await staff.GetAsync($"admin/webhook-deliveries/{id}");

        Assert.Equal(
            id, Assert.Single(ofApplication.GetProperty("items").EnumerateArray()).GetProperty("id").GetString());
        Assert.Empty(ofAnother.GetProperty("items").EnumerateArray());
        Assert.Equal("payment.succeeded", listed.GetProperty("eventType").GetString());
        Assert.Equal(WebhookDelivery.MaxAttempts, details.GetProperty("attempts").GetArrayLength());
        Assert.Equal(500, details.GetProperty("attempts")[0].GetProperty("responseStatus").GetInt32());
        Assert.Equal(1, overview.GetProperty("deadDeliveries").GetInt64());
        Assert.Equal(HttpStatusCode.NoContent, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooSoon.StatusCode);
        Assert.Equal("Merchant", monitored.GetProperty("merchant").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.NoContent, byStaff.StatusCode);
        Assert.Equal(
            "DELIVERED", after.GetProperty("details").GetProperty("delivery").GetProperty("status").GetString());

        async Task GiveUpAsync()
        {
            for (int attempt = 0; attempt < WebhookDelivery.MaxAttempts; attempt++)
            {
                await webhooks.SendLaterAsync();
            }
        }
    }

    [Fact]
    public async Task An_application_hears_only_about_the_events_it_chose()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        await using WebhookReceiver receiver = await WebhookReceiver.StartAsync();
        TestMerchant chooser = await harness.CreateMerchantAsync("Chooser");
        TestMerchant silent = await harness.CreateMerchantAsync("Silent");
        await harness.RunAsync(
            "register-webhook", chooser.ApplicationId.ToString(), receiver.Url, "payment.created", "refund.created");
        await WebhookTester.RegisterAsync(harness, silent, receiver.Url);

        InboxProcessor<WebhooksDbContext, PaymentProgressed, QueuePaymentWebhook> payments = harness.Services
            .GetRequiredService<InboxProcessor<WebhooksDbContext, PaymentProgressed, QueuePaymentWebhook>>();
        InboxProcessor<WebhooksDbContext, RefundStatusChanged, QueuePaymentWebhook> refunds = harness.Services
            .GetRequiredService<InboxProcessor<WebhooksDbContext, RefundStatusChanged, QueuePaymentWebhook>>();
        foreach (TestMerchant merchant in new[] { chooser, silent })
        {
            Guid paymentId = Guid.CreateVersion7();
            await payments.ProcessAsync("webhooks", new PaymentProgressed
            {
                Id = Guid.CreateVersion7(),
                OccurredAt = DateTimeOffset.UtcNow,
                MerchantId = merchant.Id,
                ApplicationId = merchant.ApplicationId,
                PaymentId = paymentId,
                Status = "CREATED",
            }, Cancellation);
            foreach (string status in new[] { "PENDING", "SUCCEEDED" })
            {
                await refunds.ProcessAsync("webhooks", new RefundStatusChanged
                {
                    Id = Guid.CreateVersion7(),
                    OccurredAt = DateTimeOffset.UtcNow,
                    MerchantId = merchant.Id,
                    ApplicationId = merchant.ApplicationId,
                    PaymentId = paymentId,
                    RefundId = Guid.CreateVersion7(),
                    Status = status,
                }, Cancellation);
            }
        }

        while (await harness.Services.GetRequiredService<WebhookProcessor>()
            .ProcessNextAsync(Cancellation))
        {
        }

        Assert.Equal(
            ["payment.created", "refund.created"],
            receiver.Received.Select(received => JsonDocument.Parse(received.Body).RootElement
                .GetProperty("type").GetString()).Order());
    }
}
