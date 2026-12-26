using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Providers.Infrastructure.Persistence;

public sealed class ProvidersDbContext(DbContextOptions<ProvidersDbContext> options, ITenantContext tenant)
    : ModuleDbContext(options, tenant)
{
    public const string SchemaName = "providers";

    public DbSet<ProviderSetting> Settings => Set<ProviderSetting>();

    public DbSet<ProviderHealth> Health => Set<ProviderHealth>();

    protected override string Schema => SchemaName;

    protected override void ConfigureModel(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProvidersDbContext).Assembly);
}
