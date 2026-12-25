using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AlvorPay.IntegrationTests.Payments;
using AlvorPay.IntegrationTests.Platform;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Audit.Infrastructure;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Webhooks.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace AlvorPay.IntegrationTests.Webhooks;

public sealed class WebhookTests(Containers containers)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_finished_payment_is_announced_with_a_signature_the_merchant_can_check()
    {
        await using WebhookTester tester = await WebhookTester.StartAsync(containers);
        PaymentFinished finished = await tester.FinishPaymentAsync();

        await tester.SendAsync();

        ReceivedWebhook webhook = Assert.Single(tester.Receiver.Received);
        JsonElement body = JsonDocument.Parse(webhook.Body).RootElement;
        Assert.Equal(finished.Id.ToString(), webhook.EventId);
        Assert.Equal(Sign(tester.Secret, webhook), webhook.Signature);
        Assert.InRange(
            long.Parse(webhook.Timestamp, CultureInfo.InvariantCulture),
            DateTimeOffset.UtcNow.AddMinutes(-1).ToUnixTimeSeconds(),
            DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        Assert.Equal(["id", "type", "apiVersion", "createdAt", "data"], body.EnumerateObject().Select(p => p.Name));
        Assert.Equal(finished.Id, body.GetProperty("id").GetGuid());
        Assert.Equal("payment.succeeded", body.GetProperty("type").GetString());
        Assert.EndsWith("Z", body.GetProperty("createdAt").GetString(), StringComparison.Ordinal);
        Assert.Equal(finished.PaymentId, body.GetProperty("data").GetProperty("paymentId").GetGuid());
        Assert.Equal("SUCCEEDED", body.GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(DeliveryStatus.Delivered, Assert.Single(await tester.LoadAsync()).Status);
    }

    [Fact]
    public async Task While_a_secret_is_replaced_both_sign()
    {
        await using WebhookTester tester = await WebhookTester.StartAsync(containers);
        string[] second = WebhookTester.Values(await tester.Harness.RunAsync("rotate-webhook-secret", tester.EndpointId));
        await tester.FinishPaymentAsync();
        await tester.SendAsync();
        await tester.Harness.RunAsync("revoke-webhook-secret", tester.EndpointId, tester.SecretId);
        await tester.FinishPaymentAsync();
        await tester.SendAsync();

        ReceivedWebhook[] received = [.. tester.Receiver.Received];

        Assert.Equal(
            new[] { Sign(tester.Secret, received[0]), Sign(second[2], received[0]) }.Order(StringComparer.Ordinal),
            received[0].Signature.Split(',').Order(StringComparer.Ordinal));
        Assert.Equal(Sign(second[2], received[1]), received[1].Signature);
    }

    [Fact]
    public async Task A_failed_delivery_is_repeated_with_the_same_event()
    {
        await using WebhookTester tester = await WebhookTester.StartAsync(containers);
        tester.Receiver.Respond = async context =>
        {
            context.Response.StatusCode = 503;
            await context.Response.WriteAsync("down\0" + new string('x', 5000), Cancellation);
        };
        await tester.FinishPaymentAsync();

        await tester.SendAsync();
        tester.Receiver.Respond = _ => Task.CompletedTask;
        await tester.SendLaterAsync();

        ReceivedWebhook[] received = [.. tester.Receiver.Received];
        WebhookDelivery delivery = Assert.Single(await tester.LoadAsync());
        Assert.Equal(2, received.Length);
        Assert.Equal(received[0].EventId, received[1].EventId);
        Assert.Equal(received[0].Body, received[1].Body);
        Assert.NotEqual(received[0].Timestamp, received[1].Timestamp);
        Assert.Equal([503, 200], delivery.Attempts.Select(attempt => attempt.ResponseStatus));
        Assert.Equal(500, delivery.Attempts[0].ResponseBody!.Length);
        Assert.Equal(DeliveryStatus.Delivered, delivery.Status);
    }

    [Fact]
    public async Task A_redirect_is_a_failure_and_is_not_followed()
    {
        await using WebhookTester tester = await WebhookTester.StartAsync(containers);
        tester.Receiver.Respond = context =>
        {
            context.Response.Redirect("/internal");
            return Task.CompletedTask;
        };
        await tester.FinishPaymentAsync();

        await tester.SendAsync();

        Assert.Equal("/hooks", Assert.Single(tester.Receiver.Received).Path);
        Assert.Equal(302, Assert.Single(Assert.Single(await tester.LoadAsync()).Attempts).ResponseStatus);
    }

    [Fact]
    public async Task No_answer_in_time_is_a_failure()
    {
        await using WebhookTester tester = await WebhookTester.StartAsync(containers);
        tester.Receiver.Respond = context =>
            Task.Delay(Timeout.Infinite, context.RequestAborted).ContinueWith(_ => { }, TaskScheduler.Default);
        await tester.FinishPaymentAsync();

        await tester.SendAsync();

        Assert.Equal("TIMEOUT", Assert.Single(Assert.Single(await tester.LoadAsync()).Attempts).Error);
    }

    [Fact]
    public async Task A_given_up_delivery_is_listed_and_can_be_sent_again()
    {
        await using WebhookTester tester = await WebhookTester.StartAsync(containers);
        tester.Receiver.Respond = context =>
        {
            context.Response.StatusCode = 500;
            return Task.CompletedTask;
        };
        await tester.FinishPaymentAsync();
        for (int i = 0; i < WebhookDelivery.MaxAttempts + 2; i++)
        {
            await tester.SendLaterAsync();
        }

        WebhookDelivery dead = Assert.Single(await tester.LoadAsync());
        string listed = await tester.Harness.RunAsync("list-dead-webhooks");
        tester.Receiver.Respond = _ => Task.CompletedTask;
        await tester.Harness.RunAsync("resend-webhook", dead.Id.ToString());
        await tester.SendAsync();

        Assert.Equal(DeliveryStatus.Dead, dead.Status);
        Assert.Equal(WebhookDelivery.MaxAttempts, dead.Attempts.Count);
        Assert.Contains($"delivery {dead.Id}", listed, StringComparison.Ordinal);
        Assert.EndsWith("payment.succeeded: 500", listed, StringComparison.Ordinal);
        Assert.Equal(DeliveryStatus.Delivered, Assert.Single(await tester.LoadAsync()).Status);
        Assert.Single(tester.Receiver.Received.Select(webhook => webhook.EventId).Distinct());
    }

    [Fact]
    public async Task A_crash_while_sending_leads_to_another_attempt()
    {
        await using WebhookTester tester = await WebhookTester.StartAsync(containers);
        await tester.FinishPaymentAsync();
        await tester.Processor.BeginAsync(Cancellation);

        Assert.False(await tester.Processor.ProcessNextAsync(Cancellation));
        await tester.SendLaterAsync();

        WebhookDelivery delivery = Assert.Single(await tester.LoadAsync());
        Assert.Equal(DeliveryStatus.Delivered, delivery.Status);
        Assert.Equal([null, 200], delivery.Attempts.Select(attempt => attempt.ResponseStatus));
    }

    [Fact]
    public async Task A_repeated_event_is_delivered_once()
    {
        await using WebhookTester tester = await WebhookTester.StartAsync(containers);
        PaymentFinished finished = await tester.FinishPaymentAsync();
        await tester.FinishPaymentAsync(repeat: finished);

        await tester.SendAsync();

        Assert.Single(tester.Receiver.Received);
    }

    [Fact]
    public async Task Events_go_only_to_the_application_they_belong_to()
    {
        await using WebhookTester tester = await WebhookTester.StartAsync(containers);
        TestMerchant other = await tester.Harness.CreateMerchantAsync("Other");

        await tester.FinishPaymentAsync(other);
        await tester.SendAsync();

        Assert.Empty(tester.Receiver.Received);
        Assert.Empty(await tester.LoadAsync());
    }

    [Fact]
    public async Task A_busy_endpoint_leaves_workers_for_the_others()
    {
        await using WebhookTester tester = await WebhookTester.StartAsync(containers);
        TestMerchant other = await tester.Harness.CreateMerchantAsync("Other");
        await WebhookTester.RegisterAsync(tester.Harness, other, tester.Receiver.Url);
        for (int i = 0; i < 4; i++)
        {
            await tester.FinishPaymentAsync();
        }

        await tester.FinishPaymentAsync(other);
        List<Guid?> owners = [];
        for (int i = 0; i < 4; i++)
        {
            owners.Add((await tester.Processor.BeginAsync(Cancellation)).Work?.MerchantId);
        }

        Assert.Equal([tester.Merchant.Id, tester.Merchant.Id, other.Id, null], owners);
    }

    [Fact]
    public async Task Removing_a_webhook_stops_waiting_deliveries()
    {
        await using WebhookTester tester = await WebhookTester.StartAsync(containers);
        await tester.FinishPaymentAsync();
        await tester.Harness.RunAsync("remove-webhook", tester.EndpointId);

        await tester.FinishPaymentAsync();
        await tester.SendAsync();

        Assert.Empty(tester.Receiver.Received);
        Assert.Equal(DeliveryStatus.Cancelled, Assert.Single(await tester.LoadAsync()).Status);
        await WebhookTester.RegisterAsync(tester.Harness, tester.Merchant, tester.Receiver.Url);
    }

    [Fact]
    public async Task Simultaneous_registrations_create_one_webhook()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        TestMerchant merchant = await harness.CreateMerchantAsync("Merchant");

        (int ExitCode, string Output, string Error)[] results = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ =>
            harness.TryRunAsync("register-webhook", merchant.ApplicationId.ToString(), "https://merchant.co.mz/")));

        Assert.Single(results, result => result.ExitCode == 0);
        Assert.All(results.Where(result => result.ExitCode != 0), result =>
            Assert.StartsWith("WEBHOOK_ALREADY_REGISTERED", result.Error, StringComparison.Ordinal));
    }

    [Fact]
    public async Task The_secret_is_never_stored_in_readable_form()
    {
        await using WebhookTester tester = await WebhookTester.StartAsync(containers);
        await using NpgsqlCommand command = tester.Harness.Services.GetRequiredService<NpgsqlDataSource>().CreateCommand(
            """
            SELECT string_agg(encode(encrypted_value, 'escape'), '') FROM webhooks.webhook_secrets
            UNION ALL SELECT string_agg(payload::text, '') FROM webhooks.outbox_messages
            """);
        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(Cancellation);

        while (await reader.ReadAsync(Cancellation))
        {
            Assert.DoesNotContain(tester.Secret["whsec_".Length..], reader.GetString(0), StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task The_worker_announces_a_payment_and_audits_the_webhook_by_itself()
    {
        await using WebhookTester tester = await WebhookTester.StartAsync(containers);
        await tester.Harness.EnablePaymentMethodsAsync(tester.Merchant);
        await tester.Harness.StartWorkerAsync();
        using HttpClient client =
            PlatformHarness.CreateClient(tester.Harness.StartApi(), tester.Merchant.Credential.Key);
        using HttpResponseMessage created = await PaymentTester.PostAsync(client, PaymentTester.Body(), "key-1");
        created.EnsureSuccessStatusCode();
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(Cancellation);
        timeout.CancelAfter(TimeSpan.FromSeconds(40));

        while (tester.Receiver.Received.IsEmpty || !await IsAuditedAsync(tester.Harness))
        {
            await Task.Delay(100, timeout.Token);
        }

        ReceivedWebhook webhook = Assert.Single(tester.Receiver.Received);
        Assert.Contains("payment.succeeded", webhook.Body, StringComparison.Ordinal);
        Assert.EndsWith(
            JsonDocument.Parse(webhook.Body).RootElement.GetProperty("data").GetProperty("paymentId").GetString()!,
            created.Headers.Location!.ToString(),
            StringComparison.Ordinal);
    }

    private static async Task<bool> IsAuditedAsync(PlatformHarness harness)
    {
        await using AsyncServiceScope scope = harness.CreateScope(platform: true);
        return await scope.ServiceProvider.GetRequiredService<AuditDbContext>().Entries
            .AnyAsync(entry => entry.Action == "webhook.registered", Cancellation);
    }

    /// <summary>Written from docs/api/webhooks.md, not with the production signer.</summary>
    private static string Sign(string secret, ReceivedWebhook webhook)
    {
        using HMACSHA256 hmac = new(Encoding.UTF8.GetBytes(secret));
        byte[] signature = hmac.ComputeHash(Encoding.UTF8.GetBytes($"{webhook.Timestamp}.{webhook.Body}"));
        return "v1=" + Convert.ToHexString(signature).ToLowerInvariant();
    }
}
