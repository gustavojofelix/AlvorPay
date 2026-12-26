using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using AlvorPay.Modules.Audit.Infrastructure;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using AlvorPay.Modules.Identity.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using AlvorPay.Modules.Providers.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AlvorPay.Admin;

/// <summary>
/// Applies migrations as the owner of the database, then gives the application account its permissions.
/// Nothing else uses the owner's account.
/// </summary>
public sealed class DatabaseMigrator(IConfiguration configuration)
{
    public const string OwnerConnectionStringName = "AlvorPayOwner";

    public async Task<Result> MigrateAsync(ITenantContext tenant, CancellationToken cancellationToken)
    {
        string? ownerConnectionString = configuration.GetConnectionString(OwnerConnectionStringName);
        if (string.IsNullOrWhiteSpace(ownerConnectionString))
        {
            return Result.Failure(new Error(
                "OWNER_CONNECTION_MISSING",
                $"The setting ConnectionStrings:{OwnerConnectionStringName} is required to migrate.",
                ErrorType.Validation));
        }

        NpgsqlConnectionStringBuilder application = new(
            configuration.GetConnectionString(PostgresServiceCollectionExtensions.ConnectionStringName));
        NpgsqlConnectionStringBuilder ownerSettings = new(ownerConnectionString);
        if (string.IsNullOrEmpty(application.Username) || application.Username == ownerSettings.Username)
        {
            return Result.Failure(new Error(
                "SEPARATE_ACCOUNT_REQUIRED",
                $"ConnectionStrings:{PostgresServiceCollectionExtensions.ConnectionStringName} must name a "
                + $"different database account from ConnectionStrings:{OwnerConnectionStringName}.",
                ErrorType.Validation));
        }

        // Otherwise the permissions would be granted in a database that the application does not use.
        if (application.Database != ownerSettings.Database)
        {
            return Result.Failure(new Error(
                "DATABASE_MISMATCH",
                "Both connection strings must name the same database.",
                ErrorType.Validation));
        }

        await using NpgsqlDataSource owner = NpgsqlDataSource.Create(ownerSettings);
        ModuleDbContext[] contexts =
        [
            new IdentityDbContext(Options<IdentityDbContext>(owner, IdentityDbContext.SchemaName), tenant),
            new MerchantsDbContext(Options<MerchantsDbContext>(owner, MerchantsDbContext.SchemaName), tenant),
            new ProvidersDbContext(Options<ProvidersDbContext>(owner, ProvidersDbContext.SchemaName), tenant),
            new PaymentsDbContext(Options<PaymentsDbContext>(owner, PaymentsDbContext.SchemaName), tenant),
            new WebhooksDbContext(Options<WebhooksDbContext>(owner, WebhooksDbContext.SchemaName), tenant),
            new ReconciliationDbContext(
                Options<ReconciliationDbContext>(owner, ReconciliationDbContext.SchemaName), tenant),
            new BillingDbContext(Options<BillingDbContext>(owner, BillingDbContext.SchemaName), tenant),
            new AuditDbContext(Options<AuditDbContext>(owner, AuditDbContext.SchemaName), tenant),
        ];
        try
        {
            foreach (ModuleDbContext context in contexts)
            {
                await context.Database.MigrateAsync(cancellationToken);
            }

            ApplicationAccount account = new(application.Username, application.Password ?? string.Empty);
            Result ready = await account.EnsureExistsAsync(owner, cancellationToken);
            if (ready.IsSuccess)
            {
                await account.GrantAsync(owner, contexts, cancellationToken);
            }

            return ready;
        }
        finally
        {
            foreach (ModuleDbContext context in contexts)
            {
                await context.DisposeAsync();
            }
        }
    }

    private static DbContextOptions<TContext> Options<TContext>(NpgsqlDataSource owner, string schema)
        where TContext : ModuleDbContext
    {
        DbContextOptionsBuilder<TContext> options = new();
        options.UseModuleDatabase(owner, schema);
        return options.Options;
    }
}
