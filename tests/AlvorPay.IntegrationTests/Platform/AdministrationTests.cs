using System.Net;
using AlvorPay.IntegrationTests.Payments;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Audit.Infrastructure;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace AlvorPay.IntegrationTests.Platform;

public sealed class AdministrationTests(Containers containers)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Demo_data_is_ready_for_a_first_payment_and_is_added_once()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);

        string output = await harness.RunAsync("seed-demo", "demo@example.com");
        (int exitCode, _, string error) = await harness.TryRunAsync("seed-demo", "demo@example.com");
        string key = output.Split('\n').Single(line => line.StartsWith("API key:", StringComparison.Ordinal))
            .Split(' ')[^1].Trim();
        using HttpClient client = PlatformHarness.CreateClient(harness.StartApi(), key);
        using HttpResponseMessage payment = await PaymentTester.PostAsync(client, PaymentTester.Body(), "key-1");

        Assert.Equal(HttpStatusCode.Created, payment.StatusCode);
        Assert.NotEqual(0, exitCode);
        Assert.StartsWith("ALREADY_SEEDED", error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Actions_reach_the_audit_log_once_and_without_secrets()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        await harness.StartWorkerAsync();
        TestMerchant merchant = await harness.CreateMerchantAsync("Merchant");
        await harness.RunAsync("suspend-merchant", merchant.Id.ToString());
        await harness.RunAsync("suspend-merchant", merchant.Id.ToString());
        await harness.RunAsync("activate-merchant", merchant.Id.ToString());
        await harness.RunAsync("revoke-credential", merchant.ApplicationId.ToString(), merchant.Credential.Id);

        List<AuditEntry> entries = await WaitForEntriesAsync(harness, 6);

        Assert.Equal(
            ["merchant.registered", "application.registered", "credential.issued",
             "merchant.suspended", "merchant.activated", "credential.revoked"],
            entries.Select(entry => entry.Action));
        Assert.All(entries, entry =>
        {
            Assert.Equal(merchant.Id, entry.MerchantId);
            Assert.StartsWith("admin-cli:", entry.Actor, StringComparison.Ordinal);
        });
        await using AsyncServiceScope scope = harness.CreateScope(platform: true);
        MerchantsDbContext context = scope.ServiceProvider.GetRequiredService<MerchantsDbContext>();
        List<string> payloads = await context.Database
            .SqlQuery<string>($"SELECT payload::text AS \"Value\" FROM merchants.outbox_messages")
            .ToListAsync(Cancellation);
        string secret = merchant.Credential.Key.Split('_')[^1];
        Assert.Equal(6, payloads.Count);
        Assert.All(payloads, payload => Assert.DoesNotContain(secret, payload, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("UPDATE audit.audit_entries SET actor = 'someone else'")]
    [InlineData("DELETE FROM audit.audit_entries")]
    [InlineData("TRUNCATE audit.audit_entries")]
    public async Task The_database_refuses_to_change_audit_entries_even_for_its_owner(string sql)
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        await using NpgsqlCommand command = harness.Owner.CreateCommand(sql);

        PostgresException exception =
            await Assert.ThrowsAsync<PostgresException>(() => command.ExecuteNonQueryAsync(Cancellation));

        Assert.Contains("cannot be changed", exception.MessageText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Simultaneous_requests_never_exceed_the_credential_limit()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        TestMerchant merchant = await harness.CreateMerchantAsync("Merchant");

        (int ExitCode, string Output, string Error)[] results = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(_ => harness.TryRunAsync("issue-credential", merchant.ApplicationId.ToString())));

        Assert.Single(results, result => result.ExitCode == 0);
        Assert.All(
            results.Where(result => result.ExitCode != 0),
            result => Assert.Matches("^(CONCURRENT_CHANGE|TOO_MANY_CREDENTIALS)", result.Error));
        await using AsyncServiceScope scope = harness.CreateScope(platform: true);
        Assert.Equal(2, await scope.ServiceProvider.GetRequiredService<MerchantsDbContext>()
            .Credentials.CountAsync(credential => credential.RevokedAt == null, Cancellation));
    }

    [Fact]
    public async Task Mistakes_are_reported_with_an_exit_code()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);

        (int unknownExit, _, string unknownError) =
            await harness.TryRunAsync("suspend-merchant", Guid.NewGuid().ToString());
        (int usageExit, _, string usage) = await harness.TryRunAsync("suspend-merchant", "not-an-id");

        Assert.Equal(1, unknownExit);
        Assert.StartsWith("MERCHANT_NOT_FOUND", unknownError, StringComparison.Ordinal);
        Assert.Equal(2, usageExit);
        Assert.Contains("register-merchant <name>", usage, StringComparison.Ordinal);
    }

    private static async Task<List<AuditEntry>> WaitForEntriesAsync(PlatformHarness harness, int count)
    {
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(Cancellation);
        timeout.CancelAfter(TimeSpan.FromSeconds(30));
        while (true)
        {
            await using AsyncServiceScope scope = harness.CreateScope(platform: true);
            List<AuditEntry> entries = await scope.ServiceProvider.GetRequiredService<AuditDbContext>()
                .Entries.AsNoTracking().OrderBy(entry => entry.OccurredAt).ToListAsync(timeout.Token);
            if (entries.Count >= count)
            {
                return entries;
            }

            await Task.Delay(100, timeout.Token);
        }
    }
}
