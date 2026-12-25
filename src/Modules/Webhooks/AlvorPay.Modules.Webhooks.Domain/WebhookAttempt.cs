using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Webhooks.Domain;

/// <summary>One attempt to deliver a webhook. It is saved before sending, so a crash leaves a trace.</summary>
public sealed class WebhookAttempt : IMerchantOwned
{
    public const int MaxBodyLength = 500;

    internal WebhookAttempt(Guid id, Guid deliveryId, Guid merchantId, DateTimeOffset startedAt)
    {
        Id = id;
        DeliveryId = deliveryId;
        MerchantId = merchantId;
        StartedAt = startedAt;
    }

    public Guid Id { get; }

    public Guid DeliveryId { get; }

    public Guid MerchantId { get; }

    public DateTimeOffset StartedAt { get; }

    /// <summary>Null when the worker stopped before it saw the result.</summary>
    public int? DurationMilliseconds { get; private set; }

    public int? ResponseStatus { get; private set; }

    public string? ResponseBody { get; private set; }

    public string? Error { get; private set; }

    internal void Finish(AttemptResult result)
    {
        DurationMilliseconds = (int)result.Duration.TotalMilliseconds;
        ResponseStatus = result.ResponseStatus;
        ResponseBody = result.ResponseBody is { Length: > MaxBodyLength } body
            ? body[..MaxBodyLength]
            : result.ResponseBody;
        Error = result.Error;
    }
}
