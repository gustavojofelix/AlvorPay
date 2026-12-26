namespace AlvorPay.BuildingBlocks.Contracts.Access;

/// <summary>What Alvor staff may do across merchants. The prefix keeps them apart from merchant permissions.</summary>
public static class PlatformPermissions
{
    public const string Prefix = "platform:";

    public const string DashboardRead = "platform:dashboard:read";
    public const string MerchantsRead = "platform:merchants:read";
    public const string MerchantsWrite = "platform:merchants:write";
    public const string PaymentsRead = "platform:payments:read";
    public const string ReviewsWrite = "platform:reviews:write";
    public const string ProvidersRead = "platform:providers:read";
    public const string ProvidersWrite = "platform:providers:write";
    public const string WebhooksRead = "platform:webhooks:read";
    public const string WebhooksWrite = "platform:webhooks:write";
    public const string ReconciliationRead = "platform:reconciliation:read";
    public const string ReconciliationWrite = "platform:reconciliation:write";
    public const string BillingRead = "platform:billing:read";
    public const string BillingWrite = "platform:billing:write";
    public const string UsersRead = "platform:users:read";
    public const string UsersWrite = "platform:users:write";
    public const string AuditRead = "platform:audit:read";
}
