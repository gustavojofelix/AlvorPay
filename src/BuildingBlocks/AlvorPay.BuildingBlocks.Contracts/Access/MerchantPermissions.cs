namespace AlvorPay.BuildingBlocks.Contracts.Access;

/// <summary>What a member of a merchant, or an API key, may do with that merchant's data.</summary>
public static class MerchantPermissions
{
    public const string PaymentsRead = "payments:read";
    public const string PaymentsWrite = "payments:write";
    public const string RefundsRead = "refunds:read";
    public const string RefundsWrite = "refunds:write";
    public const string CheckoutWrite = "checkout:write";
    public const string ApplicationsRead = "applications:read";
    public const string ApplicationsWrite = "applications:write";
    public const string CredentialsRead = "credentials:read";
    public const string CredentialsWrite = "credentials:write";
    public const string WebhooksRead = "webhooks:read";
    public const string WebhooksWrite = "webhooks:write";
    public const string ReportsRead = "reports:read";
    public const string MembersRead = "members:read";
    public const string MembersWrite = "members:write";
    public const string MerchantRead = "merchant:read";
    public const string MerchantWrite = "merchant:write";
    public const string BillingRead = "billing:read";
    public const string AuditRead = "audit:read";

    /// <summary>What an API key can be allowed to do. A key can never manage people, keys or webhooks.</summary>
    public static IReadOnlyList<string> ForApiKeys { get; } =
        [PaymentsRead, PaymentsWrite, RefundsRead, RefundsWrite, CheckoutWrite];
}
