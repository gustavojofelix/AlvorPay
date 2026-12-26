using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Identity.Application;
using AlvorPay.Modules.Identity.Domain;
using Xunit;

namespace AlvorPay.Modules.Identity.Tests;

public sealed class RolePermissionsTests
{
    [Fact]
    public void Merchant_and_staff_permissions_never_mix()
    {
        Assert.All(
            Enum.GetValues<MerchantRole>().SelectMany(RolePermissions.For),
            name => Assert.DoesNotContain(PlatformPermissions.Prefix, name, StringComparison.Ordinal));
        Assert.All(
            Enum.GetValues<StaffRole>().SelectMany(role => RolePermissions.For(role)),
            name => Assert.StartsWith(PlatformPermissions.Prefix, name, StringComparison.Ordinal));
    }

    [Fact]
    public void Every_role_allows_something_and_nobody_else_is_staff()
    {
        Assert.All(Enum.GetValues<MerchantRole>(), role => Assert.NotEmpty(RolePermissions.For(role)));
        Assert.All(Enum.GetValues<StaffRole>(), role => Assert.NotEmpty(RolePermissions.For(role)));
        Assert.Empty(RolePermissions.For((StaffRole?)null));
    }

    [Fact]
    public void A_viewer_can_change_nothing() => Assert.All(
        RolePermissions.For(MerchantRole.Viewer),
        name => Assert.EndsWith(":read", name, StringComparison.Ordinal));

    [Fact]
    public void Only_staff_administrators_manage_users() => Assert.Equal(
        [StaffRole.Administrator],
        Enum.GetValues<StaffRole>()
            .Where(role => RolePermissions.For(role).Contains(PlatformPermissions.UsersWrite)));
}
