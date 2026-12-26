using AlvorPay.BuildingBlocks.Domain.Tenancy;
using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Audit.Infrastructure;
using AlvorPay.Modules.Billing.Infrastructure.Persistence;
using AlvorPay.Modules.Identity.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Domain;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using AlvorPay.Modules.Providers.Infrastructure.Persistence;
using AlvorPay.Modules.Reconciliation.Domain;
using AlvorPay.Modules.Reconciliation.Infrastructure.Persistence;
using AlvorPay.Modules.Webhooks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.IntegrationTests.Platform;

public sealed class TenantIsolationTests(Containers containers)
{
    private static readonly Type[] ModuleContexts =
    [
        typeof(IdentityDbContext), typeof(MerchantsDbContext), typeof(PaymentsDbContext),
        typeof(ProvidersDbContext),
        typeof(WebhooksDbContext), typeof(AuditDbContext), typeof(ReconciliationDbContext), typeof(BillingDbContext),
    ];

    // Audit entries can describe platform actions, which have no merchant. See the remarks on the class. Only
    // staff read reconciliation, and an unexpected line in a statement belongs to no merchant.
    private static readonly Type[] UnfilteredByDesign = [typeof(AuditEntry), typeof(ReconciliationItem)];

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Queries_return_only_the_current_merchants_data()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        TestMerchant first = await harness.CreateMerchantAsync("First");
        await harness.CreateMerchantAsync("Second");

        Assert.Equal(new[] { 1, 1, 1 }, await CountAsync(harness, first.Id));
        Assert.Equal(new[] { 2, 2, 2 }, await CountAsync(harness, platform: true));
        Assert.Equal(new[] { 0, 0, 0 }, await CountAsync(harness, Guid.NewGuid()));
        Assert.Equal(new[] { 0, 0, 0 }, await CountAsync(harness));
    }

    [Fact]
    public async Task Another_merchants_data_cannot_be_changed_added_or_deleted()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        TestMerchant first = await harness.CreateMerchantAsync("First");
        TestMerchant second = await harness.CreateMerchantAsync("Second");
        await using AsyncServiceScope platform = harness.CreateScope(platform: true);
        Merchant other = await platform.ServiceProvider.GetRequiredService<MerchantsDbContext>()
            .Merchants.AsNoTracking().SingleAsync(merchant => merchant.Id == second.Id, Cancellation);

        await AssertRefusedAsync(harness, first.Id, context => context.Add(
            Modules.Merchants.Domain.Application.Register(second.Id, "Intruder", DateTimeOffset.UtcNow)));
        await AssertRefusedAsync(harness, first.Id, context => context.Update(other));
        await AssertRefusedAsync(harness, first.Id, context => context.Remove(other));
        await AssertRefusedAsync(harness, merchantId: null, context => context.Update(other));
    }

    [Fact]
    public async Task Every_merchant_owned_table_is_filtered_and_every_module_uses_its_own_schema()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        await using AsyncServiceScope scope = harness.CreateScope();
        List<string> schemas = [];
        foreach (Type contextType in ModuleContexts)
        {
            IModel model = ((ModuleDbContext)scope.ServiceProvider.GetRequiredService(contextType)).Model;
            schemas.Add(Assert.Single(model.GetEntityTypes().Select(type => type.GetSchema()).Distinct())!);
            foreach (IEntityType type in model.GetEntityTypes().Where(type =>
                !UnfilteredByDesign.Contains(type.ClrType)
                && (typeof(IMerchantOwned).IsAssignableFrom(type.ClrType)
                    || type.FindProperty(nameof(IMerchantOwned.MerchantId)) is not null)))
            {
                Assert.True(type.GetDeclaredQueryFilters().Count > 0, $"{type.ClrType.Name} has no tenant filter.");
            }
        }

        Assert.Equal(schemas.Count, schemas.Distinct().Count());
    }

    [Fact]
    public async Task Migrations_match_the_model()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        await using AsyncServiceScope scope = harness.CreateScope();

        Assert.All(ModuleContexts, contextType => Assert.False(
            ((DbContext)scope.ServiceProvider.GetRequiredService(contextType)).Database.HasPendingModelChanges(),
            $"{contextType.Name} needs a migration."));
    }

    private static async Task<int[]> CountAsync(
        PlatformHarness harness,
        Guid? merchantId = null,
        bool platform = false)
    {
        await using AsyncServiceScope scope = harness.CreateScope(merchantId, platform);
        MerchantsDbContext context = scope.ServiceProvider.GetRequiredService<MerchantsDbContext>();
        return
        [
            await context.Merchants.CountAsync(Cancellation),
            await context.Applications.CountAsync(Cancellation),
            await context.Credentials.CountAsync(Cancellation),
        ];
    }

    private static async Task AssertRefusedAsync(
        PlatformHarness harness,
        Guid? merchantId,
        Action<MerchantsDbContext> change)
    {
        await using AsyncServiceScope scope = harness.CreateScope(merchantId);
        MerchantsDbContext context = scope.ServiceProvider.GetRequiredService<MerchantsDbContext>();
        change(context);
        await Assert.ThrowsAsync<TenantViolationException>(() => context.SaveChangesAsync(Cancellation));
    }
}
