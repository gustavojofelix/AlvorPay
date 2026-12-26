using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Application;
using AlvorPay.Modules.Merchants.Domain;
using ApplicationEntity = AlvorPay.Modules.Merchants.Domain.Application;

namespace AlvorPay.Modules.Merchants.Tests;

/// <summary>Keeps data in memory. Audit records count only once they are saved.</summary>
internal sealed class FakeMerchantStore : IMerchantStore, IOutbox
{
    private readonly List<AdministrativeActionPerformed> _pending = [];

    public List<Merchant> Merchants { get; } = [];

    public List<ApplicationEntity> Applications { get; } = [];

    public List<AdministrativeActionPerformed> Audit { get; } = [];

    /// <summary>The credential of each recorded use.</summary>
    public List<Guid> Uses { get; } = [];

    public Result SaveResult { get; set; } = Result.Success();

    public IOutbox Outbox => this;

    public void Add(IntegrationEvent integrationEvent) => _pending.Add((AdministrativeActionPerformed)integrationEvent);

    public void Add(Merchant merchant) => Merchants.Add(merchant);

    public void Add(ApplicationEntity application) => Applications.Add(application);

    public Task<Merchant?> FindMerchantAsync(Guid merchantId, CancellationToken cancellationToken) =>
        Task.FromResult(Merchants.Find(merchant => merchant.Id == merchantId));

    public Task<ApplicationEntity?> FindApplicationAsync(Guid applicationId, CancellationToken cancellationToken) =>
        Task.FromResult(Applications.Find(application => application.Id == applicationId));

    public Task<CredentialLookup?> FindCredentialAsync(string keyId, CancellationToken cancellationToken)
    {
        ApiCredential? credential = Applications.SelectMany(application => application.Credentials)
            .SingleOrDefault(candidate => candidate.KeyId == keyId);
        return Task.FromResult(credential is null
            ? null
            : new CredentialLookup(credential, Applications.Single(a => a.Id == credential.ApplicationId).IsActive));
    }

    public Task RecordUseAsync(ApiCredential credential, DateTimeOffset now, CancellationToken cancellationToken)
    {
        Uses.Add(credential.Id);
        return Task.CompletedTask;
    }

    public Task<Result> SaveAsync(CancellationToken cancellationToken)
    {
        if (SaveResult.IsSuccess)
        {
            Audit.AddRange(_pending);
        }

        _pending.Clear();
        return Task.FromResult(SaveResult);
    }
}
