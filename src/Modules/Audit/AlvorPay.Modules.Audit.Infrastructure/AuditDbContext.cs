using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Audit.Infrastructure;

public sealed class AuditDbContext(DbContextOptions<AuditDbContext> options, ITenantContext tenant)
    : ModuleDbContext(options, tenant)
{
    public const string SchemaName = "audit";

    public DbSet<AuditEntry> Entries => Set<AuditEntry>();

    protected override string Schema => SchemaName;

    protected override void ConfigureModel(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfiguration(new AuditEntryConfiguration());
}
