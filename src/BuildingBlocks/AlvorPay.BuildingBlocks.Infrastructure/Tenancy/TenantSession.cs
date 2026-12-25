namespace AlvorPay.BuildingBlocks.Infrastructure.Tenancy;

/// <summary>
/// The PostgreSQL session settings that the row-level security policies read. Applied migrations
/// contain these names, so they must never change.
/// </summary>
internal static class TenantSession
{
    public const string MerchantSetting = "alvorpay.merchant_id";

    public const string PlatformSetting = "alvorpay.platform";

    public const string PlatformOn = "on";
}
