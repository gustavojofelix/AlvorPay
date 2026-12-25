using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Merchants.Domain;

/// <summary>A merchant's system that calls the API, with the credentials it uses.</summary>
public sealed class Application : IMerchantOwned
{
    public const int MaxNameLength = 200;

    /// <summary>Two allow a secret to be replaced without downtime.</summary>
    public const int MaxActiveCredentials = 2;

    private readonly List<ApiCredential> _credentials = [];

    private Application(
        Guid id,
        Guid merchantId,
        string name,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        Id = id;
        MerchantId = merchantId;
        Name = name;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; }

    public Guid MerchantId { get; }

    public string Name { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    /// <summary>Changes with the credentials, so the version check covers simultaneous changes to them.</summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    public IReadOnlyList<ApiCredential> Credentials => _credentials;

    public static Application Register(Guid merchantId, string name, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return new Application(Guid.CreateVersion7(now), merchantId, name.Trim(), now, now);
    }

    public Result<ApiCredential> IssueCredential(
        string keyId,
        byte[] secretHash,
        CredentialEnvironment environment,
        DateTimeOffset now)
    {
        if (_credentials.Count(credential => credential.IsActive) >= MaxActiveCredentials)
        {
            return Result.Failure<ApiCredential>(MerchantErrors.TooManyCredentials);
        }

        ApiCredential credential = new(
            Guid.CreateVersion7(now), MerchantId, Id, keyId, secretHash, environment, now);
        _credentials.Add(credential);
        UpdatedAt = now;
        return Result.Success(credential);
    }

    /// <returns>True if the credential was revoked now, false if it already was.</returns>
    public Result<bool> RevokeCredential(Guid credentialId, DateTimeOffset now)
    {
        ApiCredential? credential = _credentials.Find(candidate => candidate.Id == credentialId);
        if (credential is null)
        {
            return Result.Failure<bool>(MerchantErrors.CredentialNotFound);
        }

        if (!credential.IsActive)
        {
            return Result.Success(false);
        }

        credential.Revoke(now);
        UpdatedAt = now;
        return Result.Success(true);
    }
}
