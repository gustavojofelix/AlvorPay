using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.Modules.Merchants.Application;
using AlvorPay.Modules.Merchants.Domain;
using Microsoft.EntityFrameworkCore;
using ApplicationEntity = AlvorPay.Modules.Merchants.Domain.Application;

namespace AlvorPay.Modules.Merchants.Infrastructure.Persistence;

internal sealed class MerchantStore(MerchantsDbContext context, Outbox<MerchantsDbContext> outbox) : IMerchantStore
{
    public IOutbox Outbox => outbox;

    public Task<Merchant?> FindMerchantAsync(Guid merchantId, CancellationToken cancellationToken) =>
        context.Merchants.SingleOrDefaultAsync(merchant => merchant.Id == merchantId, cancellationToken);

    public Task<ApplicationEntity?> FindApplicationAsync(Guid applicationId, CancellationToken cancellationToken) =>
        context.Applications
            .Include(application => application.Credentials)
            .SingleOrDefaultAsync(application => application.Id == applicationId, cancellationToken);

    public Task<CredentialLookup?> FindCredentialAsync(string keyId, CancellationToken cancellationToken) =>
        context.Credentials.AsNoTracking()
            .Where(credential => credential.KeyId == keyId)
            .Join(
                context.Applications,
                credential => credential.ApplicationId,
                application => application.Id,
                (credential, application) => new CredentialLookup(credential, application.DisabledAt == null))
            .SingleOrDefaultAsync(cancellationToken);

    public async Task RecordUseAsync(
        ApiCredential credential,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        DateTimeOffset outdated = now - TimeSpan.FromMinutes(1);
        if (credential.LastUsedAt is null || credential.LastUsedAt < outdated)
        {
            await context.Credentials
                .Where(row => row.Id == credential.Id && (row.LastUsedAt == null || row.LastUsedAt < outdated))
                .ExecuteUpdateAsync(row => row.SetProperty(key => key.LastUsedAt, now), cancellationToken);
        }
    }

    public void Add(Merchant merchant) => context.Add(merchant);

    public void Add(ApplicationEntity application) => context.Add(application);

    public async Task<Result> SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure(MerchantErrors.ConcurrentChange);
        }
    }
}
