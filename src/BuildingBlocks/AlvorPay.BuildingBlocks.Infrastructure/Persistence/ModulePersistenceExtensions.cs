using AlvorPay.BuildingBlocks.Infrastructure.Messaging;
using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace AlvorPay.BuildingBlocks.Infrastructure.Persistence;

public static class ModulePersistenceExtensions
{
    public const string MigrationsTable = "__ef_migrations_history";

    /// <summary>Adds a module's context on the shared connection pool, with its own migration history.</summary>
    public static IServiceCollection AddModuleDbContext<TContext>(this IServiceCollection services, string schema)
        where TContext : ModuleDbContext
    {
        services.AddTenancy();
        services.AddOutbox<TContext>();
        return services.AddDbContext<TContext>((provider, options) => options.UseNpgsql(
            provider.GetRequiredService<NpgsqlDataSource>(),
            npgsql => npgsql.MigrationsHistoryTable(MigrationsTable, schema)));
    }
}
