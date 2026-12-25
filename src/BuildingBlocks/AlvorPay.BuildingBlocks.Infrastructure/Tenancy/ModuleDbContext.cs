using System.Linq.Expressions;
using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Domain.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AlvorPay.BuildingBlocks.Infrastructure.Tenancy;

/// <summary>
/// Base for every module's context. It uses the module's own schema, adds the messaging tables, hides
/// other merchants' rows from queries and refuses to save changes to them. Row-level security in the
/// database repeats the check, and also covers raw SQL (ADR-013).
/// </summary>
public abstract class ModuleDbContext(DbContextOptions options, ITenantContext tenant) : DbContext(options)
{
    protected abstract string Schema { get; }

    // Read by the query filters and the session settings. EF Core evaluates them for each query.
    internal Guid? TenantMerchantId => tenant.MerchantId;

    internal bool IsPlatform => tenant.IsPlatform;

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        EnsureChangesBelongToTenant();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        EnsureChangesBelongToTenant();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected sealed override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.AddMessagingTables();
        ConfigureModel(modelBuilder);
        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes().ToList())
        {
            if (typeof(IMerchantOwned).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(BuildFilter(entityType));
            }
        }
    }

    protected abstract void ConfigureModel(ModelBuilder modelBuilder);

    /// <summary>Builds <c>row => IsPlatform || row.MerchantId == TenantMerchantId</c>.</summary>
    private LambdaExpression BuildFilter(IMutableEntityType entityType)
    {
        // A merchant is its own tenant, so it has no MerchantId column and is compared by its key.
        string property = entityType.FindProperty(nameof(IMerchantOwned.MerchantId)) is null
            ? "Id"
            : nameof(IMerchantOwned.MerchantId);
        ParameterExpression row = Expression.Parameter(entityType.ClrType, "row");
        ConstantExpression context = Expression.Constant(this, typeof(ModuleDbContext));
        Expression owner = Expression.Convert(Expression.Property(row, property), typeof(Guid?));
        Expression isOwner = Expression.Equal(owner, Expression.Property(context, nameof(TenantMerchantId)));
        return Expression.Lambda(
            Expression.OrElse(Expression.Property(context, nameof(IsPlatform)), isOwner),
            row);
    }

    private void EnsureChangesBelongToTenant()
    {
        if (IsPlatform)
        {
            return;
        }

        foreach (EntityEntry<IMerchantOwned> entry in ChangeTracker.Entries<IMerchantOwned>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted
                && entry.Entity.MerchantId != TenantMerchantId)
            {
                throw new TenantViolationException(entry.Metadata.ClrType.Name);
            }
        }
    }
}
