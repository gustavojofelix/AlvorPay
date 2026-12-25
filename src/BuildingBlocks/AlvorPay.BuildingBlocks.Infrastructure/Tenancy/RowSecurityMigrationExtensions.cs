using Microsoft.EntityFrameworkCore.Migrations;

namespace AlvorPay.BuildingBlocks.Infrastructure.Tenancy;

/// <summary>
/// Row-level security for merchant-owned tables (ADR-013). Applied migrations call these methods, so
/// the SQL they produce must never change. Add a new method for a new kind of policy.
/// </summary>
public static class RowSecurityMigrationExtensions
{
    private const string Policy = "tenant_isolation";

    /// <summary>
    /// Limits a table to the rows of the session's merchant, or to all rows for platform operations.
    /// Rows without a merchant are visible to platform operations only.
    /// </summary>
    public static void EnableTenantIsolation(
        this MigrationBuilder migrationBuilder,
        string schema,
        string table,
        string merchantColumn = "merchant_id")
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);

        // Without WITH CHECK, PostgreSQL applies the same condition to new and changed rows.
        migrationBuilder.Sql(
            $"""
            ALTER TABLE {schema}.{table} ENABLE ROW LEVEL SECURITY;
            CREATE POLICY {Policy} ON {schema}.{table} USING (
                current_setting('{TenantSession.PlatformSetting}', true) = '{TenantSession.PlatformOn}'
                OR {merchantColumn} = nullif(current_setting('{TenantSession.MerchantSetting}', true), '')::uuid);
            """);
    }

    public static void DisableTenantIsolation(this MigrationBuilder migrationBuilder, string schema, string table)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        migrationBuilder.Sql(
            $"""
            DROP POLICY {Policy} ON {schema}.{table};
            ALTER TABLE {schema}.{table} DISABLE ROW LEVEL SECURITY;
            """);
    }
}
