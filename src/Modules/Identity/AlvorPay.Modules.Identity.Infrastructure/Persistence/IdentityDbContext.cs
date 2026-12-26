using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using AlvorPay.Modules.Identity.Domain;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Identity.Infrastructure.Persistence;

/// <remarks>Users, sessions and links belong to people, not merchants, so they have no tenant filter.</remarks>
public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options, ITenantContext tenant)
    : ModuleDbContext(options, tenant)
{
    public const string SchemaName = "identity";

    public DbSet<User> Users => Set<User>();

    public DbSet<Membership> Memberships => Set<Membership>();

    public DbSet<UserSession> Sessions => Set<UserSession>();

    public DbSet<EmailLink> Links => Set<EmailLink>();

    protected override string Schema => SchemaName;

    protected override void ConfigureModel(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
}
