using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Payments.Domain;

/// <summary>
/// One submission to a provider. It is saved before the provider is called, so its existence means that the
/// customer might be charged, even if nothing else was recorded.
/// </summary>
public sealed class PaymentAttempt : IMerchantOwned
{
    internal PaymentAttempt(
        Guid id,
        Guid paymentId,
        Guid merchantId,
        string providerCode,
        string reference,
        DateTimeOffset startedAt)
    {
        Id = id;
        PaymentId = paymentId;
        MerchantId = merchantId;
        ProviderCode = providerCode;
        Reference = reference;
        StartedAt = startedAt;
    }

    public Guid Id { get; }

    public Guid PaymentId { get; }

    public Guid MerchantId { get; }

    public string ProviderCode { get; }

    /// <summary>Our unique reference, sent to the provider.</summary>
    public string Reference { get; }

    public DateTimeOffset StartedAt { get; }

    /// <summary>When the submission call returned. Null if it never did, for example after a crash.</summary>
    public DateTimeOffset? AnsweredAt { get; private set; }

    /// <summary>What the submission call returned.</summary>
    public PaymentOutcome? Outcome { get; private set; }

    internal void RecordAnswer(PaymentOutcome outcome, DateTimeOffset now)
    {
        if (AnsweredAt is null)
        {
            AnsweredAt = now;
            Outcome = outcome;
        }
    }
}
