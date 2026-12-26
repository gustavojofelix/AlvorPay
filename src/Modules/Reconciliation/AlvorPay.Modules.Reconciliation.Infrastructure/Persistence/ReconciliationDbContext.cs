using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using AlvorPay.Modules.Reconciliation.Domain;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;

public sealed class ReconciliationDbContext(DbContextOptions<ReconciliationDbContext> options, ITenantContext tenant)
    : ModuleDbContext(options, tenant)
{
    public const string SchemaName = "reconciliation";

    public DbSet<ReconciliationBatch> Batches => Set<ReconciliationBatch>();

    public DbSet<StatementEntry> Entries => Set<StatementEntry>();

    public DbSet<ReconciliationItem> Items => Set<ReconciliationItem>();

    /// <summary>Discrepancies that nobody has explained, in batches that nothing has replaced.</summary>
    public IQueryable<ReconciliationItem> OpenItems => Items.Where(item =>
        item.Finding != MatchResult.Matched
        && item.ResolvedAt == null
        && Batches.Any(batch => batch.Id == item.BatchId && batch.Status == BatchStatus.Completed));

    protected override string Schema => SchemaName;

    protected override void ConfigureModel(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReconciliationDbContext).Assembly);
}
