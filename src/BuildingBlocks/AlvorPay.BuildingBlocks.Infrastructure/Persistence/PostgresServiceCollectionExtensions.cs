using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace AlvorPay.BuildingBlocks.Infrastructure.Persistence;

public static class PostgresServiceCollectionExtensions
{
    public const string ConnectionStringName = "AlvorPay";

    /// <summary>
    /// Adds the shared PostgreSQL connection pool. Fails at start-up if it is not configured, and refuses
    /// connections that bypass row-level security.
    /// </summary>
    public static IServiceCollection AddPostgres(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        string? connectionString = configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"The required setting ConnectionStrings:{ConnectionStringName} is missing.");
        }

        services.AddSingleton(_ => new NpgsqlDataSourceBuilder(connectionString)
            .UsePhysicalConnectionInitializer(ProtectedConnection.Verify, ProtectedConnection.VerifyAsync)
            .Build());
        services.AddHealthChecks().AddCheck<PostgresHealthCheck>("postgres", tags: ["ready"]);
        return services;
    }
}
