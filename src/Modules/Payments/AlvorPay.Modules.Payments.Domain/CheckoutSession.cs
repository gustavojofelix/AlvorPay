using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Payments.Domain;

/// <summary>
/// An offer that a customer can pay without an API key. The merchant's server decides everything but the
/// method and phone number. Several payments may belong to it, but only one without a final result.
/// </summary>
public sealed class CheckoutSession : IMerchantOwned
{
    private CheckoutSession(
        Guid id,
        Guid merchantId,
        Guid applicationId,
        string merchantReference,
        long amountMinorUnits,
        string currencyCode,
        IReadOnlyList<string> methods,
        DateTimeOffset createdAt,
        DateTimeOffset expiresAt)
    {
        Id = id;
        MerchantId = merchantId;
        ApplicationId = applicationId;
        MerchantReference = merchantReference;
        AmountMinorUnits = amountMinorUnits;
        CurrencyCode = currencyCode;
        Methods = methods;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
    }

    /// <summary>Random, because anyone who has it can read and pay the session.</summary>
    public Guid Id { get; }

    public Guid MerchantId { get; }

    public Guid ApplicationId { get; }

    public string MerchantReference { get; }

    public long AmountMinorUnits { get; }

    public string CurrencyCode { get; }

    /// <summary>What the merchant's server offers, such as <c>MPESA</c>.</summary>
    public IReadOnlyList<string> Methods { get; private set; }

    public PaymentDetails Details { get; private set; } = new();

    public DateTimeOffset CreatedAt { get; }

    /// <summary>No new payment can start from now on. A payment that already started can still finish.</summary>
    public DateTimeOffset ExpiresAt { get; }

    public static CheckoutSession Create(
        Guid merchantId,
        Guid applicationId,
        string merchantReference,
        long amountMinorUnits,
        string currencyCode,
        IReadOnlyList<string> methods,
        PaymentDetails details,
        TimeSpan lifetime,
        DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amountMinorUnits);
        return new CheckoutSession(
            Guid.NewGuid(),
            merchantId,
            applicationId,
            merchantReference,
            amountMinorUnits,
            currencyCode,
            methods,
            now,
            now + lifetime)
        {
            Details = details,
        };
    }

    public bool IsExpired(DateTimeOffset now) => now >= ExpiresAt;
}
