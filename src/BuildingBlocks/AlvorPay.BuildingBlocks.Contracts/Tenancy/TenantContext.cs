namespace AlvorPay.BuildingBlocks.Contracts.Tenancy;

/// <summary>Set once in each dependency injection scope, so a scope can never move between merchants.</summary>
public sealed class TenantContext : ITenantContext
{
    public Guid? MerchantId { get; private set; }

    public bool IsPlatform { get; private set; }

    /// <summary>Why the operation may cross merchants. Useful when debugging and reviewing.</summary>
    public string? PlatformReason { get; private set; }

    public void UseMerchant(Guid merchantId)
    {
        if (merchantId == Guid.Empty)
        {
            throw new ArgumentException("The merchant ID is empty.", nameof(merchantId));
        }

        EnsureNotSet();
        MerchantId = merchantId;
    }

    /// <summary>Allows work across merchants. Every caller must be reviewed (ADR-004).</summary>
    public void UsePlatform(string reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        EnsureNotSet();
        IsPlatform = true;
        PlatformReason = reason;
    }

    private void EnsureNotSet()
    {
        if (IsPlatform || MerchantId is not null)
        {
            throw new InvalidOperationException("The tenant of this scope is already set.");
        }
    }
}
