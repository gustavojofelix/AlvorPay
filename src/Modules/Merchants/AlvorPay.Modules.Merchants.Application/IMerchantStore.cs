using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Merchants.Domain;
using ApplicationEntity = AlvorPay.Modules.Merchants.Domain.Application;

namespace AlvorPay.Modules.Merchants.Application;

/// <summary>The module's stored data and outbox, saved together in one transaction.</summary>
public interface IMerchantStore
{
    IOutbox Outbox { get; }

    Task<Merchant?> FindMerchantAsync(Guid merchantId, CancellationToken cancellationToken);

    /// <summary>Finds an application with its credentials.</summary>
    Task<ApplicationEntity?> FindApplicationAsync(Guid applicationId, CancellationToken cancellationToken);

    /// <summary>Finds the application, merchant and credential for a public key ID.</summary>
    Task<CredentialLookup?> FindCredentialAsync(string keyId, CancellationToken cancellationToken);

    /// <summary>Remembers when a key was last used, at most once a minute.</summary>
    Task RecordUseAsync(ApiCredential credential, DateTimeOffset now, CancellationToken cancellationToken);

    void Add(Merchant merchant);

    void Add(ApplicationEntity application);

    /// <returns>A conflict when someone else changed the same data first.</returns>
    Task<Result> SaveAsync(CancellationToken cancellationToken);
}
