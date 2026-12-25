using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Merchants.Domain;

/// <summary>A business that collects payments through AlvorPay.</summary>
public sealed class Merchant : IMerchantOwned
{
    public const int MaxNameLength = 200;

    private Merchant(Guid id, string name, MerchantStatus status, DateTimeOffset createdAt, DateTimeOffset updatedAt)
    {
        Id = id;
        Name = name;
        Status = status;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; }

    public string Name { get; private set; }

    public MerchantStatus Status { get; private set; }

    /// <summary>Methods the merchant may use for new payments. None until staff enable them.</summary>
    public IReadOnlyList<string> PaymentMethods { get; private set; } = [];

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset UpdatedAt { get; private set; }

    Guid IMerchantOwned.MerchantId => Id;

    public static Merchant Register(string name, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return new Merchant(Guid.CreateVersion7(now), name.Trim(), MerchantStatus.Active, now, now);
    }

    /// <returns>False when the merchant already had this status.</returns>
    public bool ChangeStatus(MerchantStatus status, DateTimeOffset now)
    {
        if (Status == status)
        {
            return false;
        }

        Status = status;
        UpdatedAt = now;
        return true;
    }

    /// <returns>False when nothing changed.</returns>
    public bool ChangePaymentMethod(string method, bool isEnabled, DateTimeOffset now)
    {
        if (!Domain.PaymentMethods.All.Contains(method))
        {
            throw new ArgumentException("Unknown payment method.", nameof(method));
        }

        if (PaymentMethods.Contains(method) == isEnabled)
        {
            return false;
        }

        PaymentMethods = isEnabled
            ? [.. PaymentMethods, method]
            : [.. PaymentMethods.Where(enabled => enabled != method)];
        UpdatedAt = now;
        return true;
    }
}
