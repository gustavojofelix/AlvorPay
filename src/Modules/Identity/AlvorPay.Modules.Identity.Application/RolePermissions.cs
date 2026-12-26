using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application;

/// <summary>What each role allows. Roles are fixed, so a change is reviewed like any other code.</summary>
public static class RolePermissions
{
    private static readonly string[] Viewer =
    [
        MerchantPermissions.MerchantRead, MerchantPermissions.PaymentsRead, MerchantPermissions.RefundsRead,
        MerchantPermissions.ReportsRead, MerchantPermissions.ApplicationsRead,
    ];

    private static readonly string[] Finance =
        [.. Viewer, MerchantPermissions.RefundsWrite, MerchantPermissions.BillingRead];

    private static readonly string[] Developer =
    [
        .. Viewer, MerchantPermissions.ApplicationsWrite, MerchantPermissions.CredentialsRead,
        MerchantPermissions.CredentialsWrite, MerchantPermissions.WebhooksRead, MerchantPermissions.WebhooksWrite,
        MerchantPermissions.PaymentsWrite,
    ];

    private static readonly string[] Administrator =
    [
        .. Developer.Union(Finance), MerchantPermissions.MembersRead, MerchantPermissions.MembersWrite,
        MerchantPermissions.MerchantWrite, MerchantPermissions.AuditRead,
    ];

    private static readonly string[] StaffReader =
    [
        PlatformPermissions.DashboardRead, PlatformPermissions.MerchantsRead, PlatformPermissions.PaymentsRead,
        PlatformPermissions.ProvidersRead, PlatformPermissions.WebhooksRead,
    ];

    private static readonly string[] StaffOperations =
    [
        .. StaffReader, PlatformPermissions.MerchantsWrite, PlatformPermissions.ReviewsWrite,
        PlatformPermissions.WebhooksWrite, PlatformPermissions.ReconciliationRead, PlatformPermissions.AuditRead,
    ];

    private static readonly string[] StaffFinance =
    [
        .. StaffReader, PlatformPermissions.ReviewsWrite, PlatformPermissions.ReconciliationRead,
        PlatformPermissions.ReconciliationWrite, PlatformPermissions.BillingRead, PlatformPermissions.BillingWrite,
    ];

    private static readonly string[] StaffAdministrator =
    [
        .. StaffOperations.Union(StaffFinance), PlatformPermissions.ProvidersWrite,
        PlatformPermissions.UsersRead, PlatformPermissions.UsersWrite,
    ];

    public static IReadOnlyList<string> For(MerchantRole role) => role switch
    {
        // The difference is that only an owner can appoint or remove owners. See MemberAdministration.
        MerchantRole.Owner or MerchantRole.Administrator => Administrator,
        MerchantRole.Developer => Developer,
        MerchantRole.Finance => Finance,
        MerchantRole.Viewer => Viewer,
        _ => [],
    };

    public static IReadOnlyList<string> For(StaffRole? role) => role switch
    {
        StaffRole.Administrator => StaffAdministrator,
        StaffRole.Operations => StaffOperations,
        StaffRole.Finance => StaffFinance,
        StaffRole.Support => StaffReader,
        _ => [],
    };
}
