using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using AlvorPay.Modules.Merchants.Domain;
using Microsoft.EntityFrameworkCore;
using ApplicationEntity = AlvorPay.Modules.Merchants.Domain.Application;

namespace AlvorPay.Modules.Merchants.Infrastructure.Persistence;

public sealed class MerchantsDbContext(DbContextOptions<MerchantsDbContext> options, ITenantContext tenant)
    : ModuleDbContext(options, tenant)
{
    public const string SchemaName = "merchants";

    public DbSet<Merchant> Merchants => Set<Merchant>();

    public DbSet<ApplicationEntity> Applications => Set<ApplicationEntity>();

    public DbSet<ApiCredential> Credentials => Set<ApiCredential>();

    protected override string Schema => SchemaName;

    protected override void ConfigureModel(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MerchantsDbContext).Assembly);
}
