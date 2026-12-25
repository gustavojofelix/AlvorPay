using AlvorPay.Admin;
using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace AlvorPay.IntegrationTests.Platform;

/// <summary>What PostgreSQL itself enforces, tested with raw SQL that skips the EF Core filters (ADR-013).</summary>
public sealed class DatabaseProtectionTests(Containers containers)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Raw_sql_reads_only_the_current_merchants_rows()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        TestMerchant first = await harness.CreateMerchantAsync("First");
        await harness.CreateMerchantAsync("Second");

        Assert.Equal(1, await CountMerchantsAsync(harness, first.Id));
        Assert.Equal(2, await CountMerchantsAsync(harness, platform: true));
        Assert.Equal(0, await CountMerchantsAsync(harness, Guid.NewGuid()));
        Assert.Equal(0, await CountMerchantsAsync(harness));
    }

    [Fact]
    public async Task Raw_sql_cannot_write_another_merchants_rows()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        TestMerchant first = await harness.CreateMerchantAsync("First");
        TestMerchant second = await harness.CreateMerchantAsync("Second");
        await using AsyncServiceScope scope = harness.CreateScope(first.Id);
        MerchantsDbContext context = scope.ServiceProvider.GetRequiredService<MerchantsDbContext>();

        int renamed = await context.Database.ExecuteSqlAsync(
            $"UPDATE merchants.applications SET name = 'Renamed'", Cancellation);
        PostgresException moved = await Assert.ThrowsAsync<PostgresException>(() => context.Database.ExecuteSqlAsync(
            $"UPDATE merchants.applications SET merchant_id = {second.Id}", Cancellation));

        Assert.Equal(1, renamed);
        Assert.Contains("row-level security", moved.MessageText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_pooled_connection_does_not_keep_the_previous_tenant()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        await harness.CreateMerchantAsync("Merchant");
        int platformConnection = await GetConnectionIdAsync(harness, platform: true);

        int nextConnection = await GetConnectionIdAsync(harness, platform: false);
        int visible = await CountMerchantsAsync(harness);
        await using NpgsqlCommand direct = harness.Services.GetRequiredService<NpgsqlDataSource>()
            .CreateCommand("SELECT count(*)::int FROM merchants.merchants");

        Assert.Equal(platformConnection, nextConnection);
        Assert.Equal(0, visible);
        Assert.Equal(0, await direct.ExecuteScalarAsync(Cancellation));
    }

    [Fact]
    public async Task Every_table_with_merchant_data_has_row_level_security()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        await using NpgsqlCommand command = harness.Owner.CreateCommand(
            """
            SELECT t.oid::regclass::text, t.relrowsecurity AND EXISTS (SELECT 1 FROM pg_policy p WHERE p.polrelid = t.oid)
            FROM pg_class t
            WHERE t.relkind IN ('r', 'p') AND (t.oid = 'merchants.merchants'::regclass OR EXISTS (
                SELECT 1 FROM pg_attribute a WHERE a.attrelid = t.oid AND a.attname = 'merchant_id'))
            """);
        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(Cancellation);
        Dictionary<string, bool> tables = [];
        while (await reader.ReadAsync(Cancellation))
        {
            tables.Add(reader.GetString(0), reader.GetBoolean(1));
        }

        Assert.Contains("payments.payments", tables.Keys);
        Assert.Contains("audit.audit_entries", tables.Keys);
        Assert.Empty(tables.Where(table => !table.Value).Select(table => table.Key));
    }

    [Theory]
    [InlineData("DELETE FROM payments.payments")]
    [InlineData("DELETE FROM payments.payment_attempts")]
    [InlineData("DELETE FROM merchants.merchants")]
    [InlineData("DELETE FROM webhooks.webhook_attempts")]
    [InlineData("UPDATE payments.payment_transitions SET reason = 'x'")]
    [InlineData("UPDATE audit.audit_entries SET actor = 'x'")]
    [InlineData("TRUNCATE payments.idempotency_records")]
    [InlineData("ALTER TABLE payments.payments DISABLE ROW LEVEL SECURITY")]
    [InlineData("ALTER TABLE payments.payments DISABLE TRIGGER payments_keep")]
    [InlineData("DROP POLICY tenant_isolation ON payments.payments")]
    [InlineData("DROP TABLE payments.payments")]
    [InlineData("CREATE TABLE payments.extra (id int)")]
    [InlineData("SELECT * FROM payments.__ef_migrations_history")]
    public async Task The_application_account_cannot_remove_history_or_change_the_database(string sql)
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        await using AsyncServiceScope scope = harness.CreateScope(platform: true);
        MerchantsDbContext context = scope.ServiceProvider.GetRequiredService<MerchantsDbContext>();

        PostgresException exception = await Assert.ThrowsAsync<PostgresException>(
            () => context.Database.ExecuteSqlRawAsync(sql, Cancellation));

        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, exception.SqlState);
    }

    [Fact]
    public async Task Accounts_that_bypass_row_level_security_are_refused()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        string tableOwner = $"owner_{Guid.NewGuid():N}";
        await using (NpgsqlCommand create = harness.Owner.CreateCommand(
            $"CREATE ROLE {tableOwner} LOGIN PASSWORD 'test'; ALTER TABLE payments.payments OWNER TO {tableOwner}"))
        {
            await create.ExecuteNonQueryAsync(Cancellation);
        }

        string tableOwnerConnection = new NpgsqlConnectionStringBuilder(harness.OwnerConnectionString)
        {
            Username = tableOwner,
            Password = "test",
        }.ConnectionString;

        await AssertRefusedAsync(harness.OwnerConnectionString);
        await AssertRefusedAsync(tableOwnerConnection);
    }

    [Fact]
    public async Task Migrating_again_changes_nothing_and_restores_permissions()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        TestMerchant merchant = await harness.CreateMerchantAsync("Merchant");
        await using (NpgsqlCommand grant = harness.Owner.CreateCommand(
            "GRANT DELETE ON merchants.merchants TO alvorpay_app"))
        {
            await grant.ExecuteNonQueryAsync(Cancellation);
        }

        await harness.RunAsync("migrate");

        Assert.Equal(1, await CountMerchantsAsync(harness, merchant.Id));
        await using NpgsqlCommand check = harness.Owner.CreateCommand(
            "SELECT has_table_privilege('alvorpay_app', 'merchants.merchants', 'DELETE')");
        Assert.Equal(false, await check.ExecuteScalarAsync(Cancellation));
    }

    [Fact]
    public async Task Migrating_needs_two_accounts_on_one_database_and_a_safe_application_account()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        string administrator = $"admin_{Guid.NewGuid():N}";
        await using (NpgsqlCommand create = harness.Owner.CreateCommand($"CREATE ROLE {administrator} SUPERUSER"))
        {
            await create.ExecuteNonQueryAsync(Cancellation);
        }

        string owner = harness.OwnerConnectionString;

        Assert.Equal("OWNER_CONNECTION_MISSING", await MigrateAsync(owner, null));
        Assert.Equal("SEPARATE_ACCOUNT_REQUIRED", await MigrateAsync(owner, owner));
        Assert.Equal("DATABASE_MISMATCH", await MigrateAsync(With(owner, "someone", "x", "elsewhere"), owner));
        Assert.Equal("APPLICATION_ACCOUNT_UNSAFE", await MigrateAsync(With(owner, administrator, "x"), owner));
        Assert.Equal("APPLICATION_PASSWORD_INVALID", await MigrateAsync(With(owner, "someone", "palavra-ç"), owner));
    }

    private static string With(string connectionString, string userName, string password, string? database = null)
    {
        NpgsqlConnectionStringBuilder builder = new(connectionString) { Username = userName, Password = password };
        builder.Database = database ?? builder.Database;
        return builder.ConnectionString;
    }

    private static async Task<string> MigrateAsync(string application, string? owner)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:AlvorPay"] = application,
                ["ConnectionStrings:AlvorPayOwner"] = owner,
            })
            .Build();
        Result result = await new DatabaseMigrator(configuration).MigrateAsync(new TenantContext(), Cancellation);
        return result.Error.Code;
    }

    private static async Task AssertRefusedAsync(string connectionString)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("ConnectionStrings:AlvorPay", connectionString)])
            .Build();
        await using ServiceProvider services =
            new ServiceCollection().AddLogging().AddPostgres(configuration).BuildServiceProvider();
        NpgsqlDataSource dataSource = services.GetRequiredService<NpgsqlDataSource>();

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await dataSource.OpenConnectionAsync(Cancellation));

        Assert.Contains("bypasses row-level security", exception.Message, StringComparison.Ordinal);
        Assert.Throws<InvalidOperationException>(dataSource.OpenConnection);
    }

    private static Task<int> CountMerchantsAsync(
        PlatformHarness harness,
        Guid? merchantId = null,
        bool platform = false) =>
        QueryAsync(harness, "SELECT count(*)::int AS \"Value\" FROM merchants.merchants", merchantId, platform);

    private static Task<int> GetConnectionIdAsync(PlatformHarness harness, bool platform) =>
        QueryAsync(harness, "SELECT pg_backend_pid() AS \"Value\"", merchantId: null, platform);

    private static async Task<int> QueryAsync(PlatformHarness harness, string sql, Guid? merchantId, bool platform)
    {
        await using AsyncServiceScope scope = harness.CreateScope(merchantId, platform);
        List<int> values = await scope.ServiceProvider.GetRequiredService<MerchantsDbContext>()
            .Database.SqlQueryRaw<int>(sql).ToListAsync(Cancellation);
        return values[0];
    }
}
