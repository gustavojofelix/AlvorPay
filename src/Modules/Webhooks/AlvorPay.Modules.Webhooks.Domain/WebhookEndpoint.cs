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
        IReadOnlyList<string> events,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        Id = id;
        MerchantId = merchantId;
        ApplicationId = applicationId;
        Url = url;
        Events = events;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; }

    public Guid MerchantId { get; }

    public Guid ApplicationId { get; }

    public string Url { get; private set; }

    /// <summary>What the application wants to hear about. See <see cref="WebhookEventTypes"/>.</summary>
    public IReadOnlyList<string> Events { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    /// <summary>Changes with the secrets too, so that two simultaneous changes conflict.</summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>While it is set, deliveries wait. Nothing is lost: they are sent after resuming.</summary>
    public DateTimeOffset? PausedAt { get; private set; }

    public DateTimeOffset? RemovedAt { get; private set; }

    public bool IsActive => RemovedAt is null;

    public IReadOnlyList<WebhookSecret> Secrets => _secrets;

    public IEnumerable<WebhookSecret> ActiveSecrets => _secrets.Where(secret => secret.RevokedAt is null);

    public static Result<WebhookEndpoint> Register(
        Guid merchantId,
        Guid applicationId,
        string url,
        IReadOnlyList<string> events,
        DateTimeOffset now)
    {
        if (!IsAcceptable(url, out Uri? address))
        {
            return Result.Failure<WebhookEndpoint>(WebhookErrors.InvalidUrl);
        }

        return AreAcceptable(events)
            ? Result.Success(new WebhookEndpoint(
                Guid.CreateVersion7(now), merchantId, applicationId, address!.AbsoluteUri, events, now, now))
            : Result.Failure<WebhookEndpoint>(WebhookErrors.InvalidEvents);
    }

    public static bool AreAcceptable(IReadOnlyList<string> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        return events.Count > 0
            && events.Distinct().Count() == events.Count
            && events.All(WebhookEventTypes.All.Contains);
    }

    /// <summary>Applies to events from now on. What is already waiting is still sent.</summary>
    public Result ChooseEvents(IReadOnlyList<string> events, DateTimeOffset now)
    {
        if (!AreAcceptable(events))
        {
            return Result.Failure(WebhookErrors.InvalidEvents);
        }

        Events = events;
        UpdatedAt = now;
        return Result.Success();
    }

    /// <summary>Also applies to deliveries that are waiting. The secrets stay the same.</summary>
    public Result ChangeAddress(string url, DateTimeOffset now)
    {
        if (!IsAcceptable(url, out Uri? address))
        {
            return Result.Failure(WebhookErrors.InvalidUrl);
        }

        Url = address!.AbsoluteUri;
        UpdatedAt = now;
        return Result.Success();
    }

    /// <summary>Returns false when nothing changes.</summary>
    public bool SetPaused(bool isPaused, DateTimeOffset now)
    {
        if (isPaused == PausedAt is not null)
        {
            return false;
        }

        PausedAt = isPaused ? now : null;
        UpdatedAt = now;
        return true;
    }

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
