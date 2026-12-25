using Npgsql;

namespace AlvorPay.BuildingBlocks.Infrastructure.Persistence;

/// <summary>
/// Refuses a database account that row-level security does not apply to, such as a superuser or the
/// owner of the tables. Without this check, a wrong connection string would silently remove the protection.
/// </summary>
internal static class ProtectedConnection
{
    private const string Sql =
        """
        SELECT rolsuper OR rolbypassrls OR EXISTS (
            SELECT 1 FROM pg_class WHERE relrowsecurity AND NOT row_security_active(oid))
        FROM pg_roles WHERE rolname = current_user
        """;

    public static void Verify(NpgsqlConnection connection)
    {
        using NpgsqlCommand command = new(Sql, connection);
        Refuse(command.ExecuteScalar(), connection);
    }

    public static async Task VerifyAsync(NpgsqlConnection connection)
    {
        await using NpgsqlCommand command = new(Sql, connection);
        Refuse(await command.ExecuteScalarAsync(), connection);
    }

    private static void Refuse(object? isUnprotected, NpgsqlConnection connection)
    {
        if (isUnprotected is not false)
        {
            throw new InvalidOperationException(
                $"The database account '{connection.UserName}' bypasses row-level security. "
                + $"ConnectionStrings:{PostgresServiceCollectionExtensions.ConnectionStringName} must use the "
                + "application account, not the owner of the database.");
        }
    }
}
