using System.Text;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Npgsql;

namespace AlvorPay.Admin;

/// <summary>
/// The database account of the API, the worker and the everyday commands. It can read and write rows, but
/// cannot change tables, and can delete only temporary records (ADR-013).
/// </summary>
internal sealed class ApplicationAccount(string name, string password)
{
    /// <summary>Temporary records that maintenance removes. Nothing else may be deleted.</summary>
    private static readonly string[] Deletable = ["outbox_messages", "inbox_messages", "idempotency_records"];

    /// <summary>Histories that only ever grow.</summary>
    private static readonly string[] AppendOnly =
        ["audit_entries", "payment_transitions", "refund_transitions", "provider_callbacks", "statement_entries",
        "invoice_events"];

    private readonly string _quotedName = $"\"{name.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";

    /// <summary>Creates the account if it does not exist. An existing account keeps its password.</summary>
    public async Task<Result> EnsureExistsAsync(NpgsqlDataSource owner, CancellationToken cancellationToken)
    {
        await using NpgsqlCommand find = owner.CreateCommand(
            "SELECT rolbypassrls OR pg_has_role(oid, current_user, 'MEMBER') FROM pg_roles WHERE rolname = $1");
        find.Parameters.AddWithValue(name);
        object? hasTooMuchAccess = await find.ExecuteScalarAsync(cancellationToken);
        if (hasTooMuchAccess is true)
        {
            return Result.Failure(new Error(
                "APPLICATION_ACCOUNT_UNSAFE",
                $"The database account '{name}' is a superuser, acts as the owner or bypasses row-level security.",
                ErrorType.Validation));
        }

        if (hasTooMuchAccess is not null)
        {
            return Result.Success();
        }

        if (password.Length == 0 || !Ascii.IsValid(password))
        {
            return Result.Failure(new Error(
                "APPLICATION_PASSWORD_INVALID",
                "A new application account needs a password that contains only ASCII characters.",
                ErrorType.Validation));
        }

        await using NpgsqlCommand create = owner.CreateCommand(
            $"CREATE ROLE {_quotedName} LOGIN PASSWORD '{ScramVerifier.Create(password)}'");
        await create.ExecuteNonQueryAsync(cancellationToken);
        return Result.Success();
    }

    /// <summary>Replaces the account's permissions in each module's schema, all at once.</summary>
    public async Task GrantAsync(
        NpgsqlDataSource owner,
        IEnumerable<ModuleDbContext> contexts,
        CancellationToken cancellationToken)
    {
        StringBuilder sql = new();
        foreach (IGrouping<string, string> schema in contexts
            .SelectMany(context => context.Model.GetEntityTypes())
            .Where(entityType => entityType.GetTableName() is not null)
            .GroupBy(entityType => entityType.GetSchema()!, entityType => entityType.GetTableName()!))
        {
            sql.AppendLine($"REVOKE ALL ON ALL TABLES IN SCHEMA {schema.Key} FROM {_quotedName};");
            sql.AppendLine($"GRANT USAGE ON SCHEMA {schema.Key} TO {_quotedName};");
            foreach (string table in schema.Distinct())
            {
                sql.AppendLine($"GRANT {PermissionsOn(table)} ON {schema.Key}.{table} TO {_quotedName};");
            }
        }

        await using NpgsqlConnection connection = await owner.OpenConnectionAsync(cancellationToken);
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using NpgsqlCommand command = new(sql.ToString(), connection, transaction);
        await command.ExecuteNonQueryAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static string PermissionsOn(string table)
    {
        if (AppendOnly.Contains(table))
        {
            return "SELECT, INSERT";
        }

        return Deletable.Contains(table) ? "SELECT, INSERT, UPDATE, DELETE" : "SELECT, INSERT, UPDATE";
    }
}
