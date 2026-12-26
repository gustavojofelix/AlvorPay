using System.Security.Cryptography;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Webhooks.Domain;

namespace AlvorPay.Modules.Webhooks.Application.Administration;

/// <summary>Manages endpoints and their secrets. Every change is audited.</summary>
public sealed class WebhookAdministration(
    IWebhookStore store,
    IApplicationDirectory applications,
    ISecretProtector protector,
    TimeProvider timeProvider)
{
    /// <summary>Lets secret scanners recognise a leaked secret.</summary>
    private const string SecretPrefix = "whsec_";
    private const string Endpoint = "webhook-endpoint";

    /// <param name="applicationId">The application that receives the webhooks.</param>
    /// <param name="url">Where to send them.</param>
    /// <param name="events">What to send, or null for <see cref="WebhookEventTypes.Default"/>.</param>
    /// <param name="actor">Who asks for it.</param>
    /// <param name="cancellationToken">Stops the work.</param>
    public async Task<Result<NewSecret>> RegisterAsync(
        Guid applicationId,
        string url,
        IReadOnlyList<string>? events,
        Actor actor,
        CancellationToken cancellationToken)
    {
        Guid? merchantId = await applications.FindMerchantIdAsync(applicationId, cancellationToken);
        if (merchantId is null)
        {
            return Result.Failure<NewSecret>(WebhookErrors.ApplicationNotFound);
        }

        Result<WebhookEndpoint> registered = WebhookEndpoint.Register(
            merchantId.Value, applicationId, url, events ?? WebhookEventTypes.Default, timeProvider.GetUtcNow());
        if (!registered.IsSuccess)
        {
            return Result.Failure<NewSecret>(registered.Error);
        }

        if (await store.FindActiveEndpointAsync(applicationId, cancellationToken) is not null)
        {
            return Result.Failure<NewSecret>(WebhookErrors.AlreadyRegistered);
        }

        store.Add(registered.Value);
        return await AddSecretAsync(registered.Value, "webhook.registered", actor, cancellationToken);
    }

    public async Task<Result> ChooseEventsAsync(
        Guid endpointId,
        IReadOnlyList<string> events,
        Actor actor,
        CancellationToken cancellationToken)
    {
        if (await FindActiveAsync(endpointId, cancellationToken) is not { } endpoint)
        {
            return Result.Failure(WebhookErrors.EndpointNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Result chosen = endpoint.ChooseEvents(events, now);
        if (!chosen.IsSuccess)
        {
            return chosen;
        }

        store.Outbox.Record(actor, "webhook.events-chosen", Endpoint, endpoint.Id, endpoint.MerchantId, now);
        return await store.SaveAsync(cancellationToken);
    }

    public async Task<Result> ChangeAddressAsync(
        Guid endpointId,
        string url,
        Actor actor,
        CancellationToken cancellationToken)
    {
        if (await FindActiveAsync(endpointId, cancellationToken) is not { } endpoint)
        {
            return Result.Failure(WebhookErrors.EndpointNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Result changed = endpoint.ChangeAddress(url, now);
        if (!changed.IsSuccess)
        {
            return changed;
        }

        store.Outbox.Record(actor, "webhook.address-changed", Endpoint, endpoint.Id, endpoint.MerchantId, now);
        return await store.SaveAsync(cancellationToken);
    }

    /// <summary>Pausing keeps every delivery waiting until the webhook is resumed.</summary>
    public async Task<Result> SetPausedAsync(
        Guid endpointId,
        bool isPaused,
        Actor actor,
        CancellationToken cancellationToken)
    {
        if (await FindActiveAsync(endpointId, cancellationToken) is not { } endpoint)
        {
            return Result.Failure(WebhookErrors.EndpointNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        if (!endpoint.SetPaused(isPaused, now))
        {
            return Result.Success();
        }

        store.Outbox.Record(
            actor, isPaused ? "webhook.paused" : "webhook.resumed", Endpoint, endpoint.Id, endpoint.MerchantId, now);
        return await store.SaveAsync(cancellationToken);
    }

    /// <summary>Adds a second secret. Both sign every webhook until the old one is revoked.</summary>
    public async Task<Result<NewSecret>> RotateSecretAsync(
        Guid endpointId,
        Actor actor,
        CancellationToken cancellationToken) =>
        await FindActiveAsync(endpointId, cancellationToken) is { } endpoint
            ? await AddSecretAsync(endpoint, "webhook.secret-added", actor, cancellationToken)
            : Result.Failure<NewSecret>(WebhookErrors.EndpointNotFound);

    public async Task<Result> RevokeSecretAsync(
        Guid endpointId,
        Guid secretId,
        Actor actor,
        CancellationToken cancellationToken)
    {
        if (await FindActiveAsync(endpointId, cancellationToken) is not { } endpoint)
        {
            return Result.Failure(WebhookErrors.EndpointNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Result revoked = endpoint.RevokeSecret(secretId, now);
        if (!revoked.IsSuccess)
        {
            return revoked;
        }

        store.Outbox.Record(actor, "webhook.secret-revoked", "webhook-secret", secretId, endpoint.MerchantId, now);
        return await store.SaveAsync(cancellationToken);
    }

    /// <summary>Stops the webhook. Deliveries that have not succeeded are cancelled when they fall due.</summary>
    public async Task<Result> RemoveAsync(Guid endpointId, Actor actor, CancellationToken cancellationToken)
    {
        if (await FindActiveAsync(endpointId, cancellationToken) is not { } endpoint)
        {
            return Result.Failure(WebhookErrors.EndpointNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        endpoint.Remove(now);
        store.Outbox.Record(actor, "webhook.removed", Endpoint, endpoint.Id, endpoint.MerchantId, now);
        return await store.SaveAsync(cancellationToken);
    }

    public async Task<Result> SendAgainAsync(Guid deliveryId, Actor actor, CancellationToken cancellationToken)
    {
        WebhookDelivery? delivery = await store.FindDeliveryAsync(deliveryId, cancellationToken);
        if (delivery is null)
        {
            return Result.Failure(WebhookErrors.DeliveryNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Result again = delivery.SendAgain(now);
        if (!again.IsSuccess)
        {
            return again;
        }

        store.Outbox.Record(
            actor, "webhook.sent-again", "webhook-delivery", delivery.Id, delivery.MerchantId, now);
        return await store.SaveAsync(cancellationToken);
    }

    private async Task<WebhookEndpoint?> FindActiveAsync(Guid endpointId, CancellationToken cancellationToken) =>
        await store.FindEndpointAsync(endpointId, cancellationToken) is { IsActive: true } endpoint ? endpoint : null;

    private async Task<Result<NewSecret>> AddSecretAsync(
        WebhookEndpoint endpoint,
        string action,
        Actor actor,
        CancellationToken cancellationToken)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        Guid secretId = Guid.CreateVersion7(now);
        string secret = SecretPrefix + RandomNumberGenerator.GetHexString(64, lowercase: true);
        ProtectedSecret stored = protector.Protect(secretId, secret);
        Result added = endpoint.AddSecret(secretId, stored.EncryptionKeyId, stored.EncryptedValue, now);
        if (!added.IsSuccess)
        {
            return Result.Failure<NewSecret>(added.Error);
        }

        store.Outbox.Record(actor, action, Endpoint, endpoint.Id, endpoint.MerchantId, now);
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess
            ? Result.Success(new NewSecret(endpoint.Id, secretId, secret))
            : Result.Failure<NewSecret>(saved.Error);
    }
}
