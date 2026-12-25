using System.Net;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Webhooks.Domain;

/// <summary>Where an application receives its webhooks. An application has at most one active endpoint.</summary>
public sealed class WebhookEndpoint : IMerchantOwned
{
    public const int MaxUrlLength = 500;

    /// <summary>Two, so a secret can be replaced without rejecting any webhook.</summary>
    public const int MaxActiveSecrets = 2;

    private readonly List<WebhookSecret> _secrets = [];

    private WebhookEndpoint(
        Guid id,
        Guid merchantId,
        Guid applicationId,
        string url,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        Id = id;
        MerchantId = merchantId;
        ApplicationId = applicationId;
        Url = url;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; }

    public Guid MerchantId { get; }

    public Guid ApplicationId { get; }

    public string Url { get; }

    public DateTimeOffset CreatedAt { get; }

    /// <summary>Changes with the secrets too, so that two simultaneous changes conflict.</summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    public DateTimeOffset? RemovedAt { get; private set; }

    public bool IsActive => RemovedAt is null;

    public IReadOnlyList<WebhookSecret> Secrets => _secrets;

    public IEnumerable<WebhookSecret> ActiveSecrets => _secrets.Where(secret => secret.RevokedAt is null);

    public static Result<WebhookEndpoint> Register(
        Guid merchantId,
        Guid applicationId,
        string url,
        DateTimeOffset now) =>
        IsAcceptable(url, out Uri? address)
            ? Result.Success(new WebhookEndpoint(
                Guid.CreateVersion7(now), merchantId, applicationId, address!.AbsoluteUri, now, now))
            : Result.Failure<WebhookEndpoint>(WebhookErrors.InvalidUrl);

    public Result AddSecret(Guid secretId, string encryptionKeyId, byte[] encryptedValue, DateTimeOffset now)
    {
        if (ActiveSecrets.Count() >= MaxActiveSecrets)
        {
            return Result.Failure(WebhookErrors.TooManySecrets);
        }

        _secrets.Add(new WebhookSecret(secretId, Id, MerchantId, encryptionKeyId, encryptedValue, now));
        UpdatedAt = now;
        return Result.Success();
    }

    public Result RevokeSecret(Guid secretId, DateTimeOffset now)
    {
        WebhookSecret? secret = ActiveSecrets.SingleOrDefault(candidate => candidate.Id == secretId);
        if (secret is null)
        {
            return Result.Failure(WebhookErrors.SecretNotFound);
        }

        if (ActiveSecrets.Count() == 1)
        {
            return Result.Failure(WebhookErrors.LastSecret);
        }

        secret.Revoke(now);
        UpdatedAt = now;
        return Result.Success();
    }

    public void Remove(DateTimeOffset now)
    {
        RemovedAt = now;
        UpdatedAt = now;
    }

    /// <summary>
    /// A first check that catches mistakes. The real protection is at connection time, because a public
    /// name can point to a private address.
    /// </summary>
    private static bool IsAcceptable(string url, out Uri? address) =>
        Uri.TryCreate(url, UriKind.Absolute, out address)
        && address.Scheme == Uri.UriSchemeHttps
        && address.AbsoluteUri.Length <= MaxUrlLength
        && address.UserInfo.Length == 0
        && address.Fragment.Length == 0
        && address.HostNameType == UriHostNameType.Dns
        && address.IdnHost.TrimEnd('.').Contains('.', StringComparison.Ordinal)
        && !IPAddress.TryParse(address.IdnHost, out _);
}
