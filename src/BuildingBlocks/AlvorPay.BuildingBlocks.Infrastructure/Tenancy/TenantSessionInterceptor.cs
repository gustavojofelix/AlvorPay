using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AlvorPay.BuildingBlocks.Infrastructure.Tenancy;

/// <summary>
/// Tells PostgreSQL whose data a connection may touch, each time EF Core opens one. Both settings are
/// always written, so nothing is left over from the previous user of a pooled connection.
/// </summary>
internal sealed class TenantSessionInterceptor : DbConnectionInterceptor
{
    public static readonly TenantSessionInterceptor Instance = new();

    private const string Sql =
        $"SELECT set_config('{TenantSession.MerchantSetting}', @merchant, false), "
        + $"set_config('{TenantSession.PlatformSetting}', @platform, false)";

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        using DbCommand command = CreateCommand(connection, eventData.Context);
        command.ExecuteNonQuery();
    }

    public override async Task ConnectionOpenedAsync(
        DbConnection connection,
        ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        await using DbCommand command = CreateCommand(connection, eventData.Context);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static DbCommand CreateCommand(DbConnection connection, DbContext? context)
    {
        ModuleDbContext? module = context as ModuleDbContext;
        DbCommand command = connection.CreateCommand();
        command.CommandText = Sql;
        AddParameter(command, "merchant", module?.TenantMerchantId?.ToString() ?? string.Empty);
        AddParameter(command, "platform", module is { IsPlatform: true } ? TenantSession.PlatformOn : string.Empty);
        return command;
    }

    private static void AddParameter(DbCommand command, string name, string value)
    {
        DbParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
