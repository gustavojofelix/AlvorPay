namespace AlvorPay.BuildingBlocks.Contracts.Tenancy;

/// <summary>
/// Whose data the current operation may touch. With neither value set, no merchant data is visible.
/// </summary>
public interface ITenantContext
{
    Guid? MerchantId { get; }

    /// <summary>True for named platform operations that may work across merchants.</summary>
    bool IsPlatform { get; }
}
