extern alias api;

using System.Net;
using System.Text.Json;
using AlvorPay.IntegrationTests.Platform;
using AlvorPay.IntegrationTests.Support;

namespace AlvorPay.IntegrationTests.Identity;

public sealed class MembershipTests(Containers containers)
{
    [Fact]
    public async Task Members_reach_their_own_merchants_only()
    {
        await using PortalTester portal = await PortalTester.StartAsync(containers);
        TestMerchant first = await portal.Harness.CreateMerchantAsync("First");
        TestMerchant second = await portal.Harness.CreateMerchantAsync("Second");
        PortalUser ana = await portal.AddMemberAsync(first, "ana@example.com", "OWNER");
        await portal.AddMemberAsync(second, "rui@example.com", "OWNER");

        JsonElement members = await ana.GetAsync($"portal/merchants/{first.Id}/members");
        Assert.Equal("ana@example.com", Assert.Single(members.EnumerateArray()).GetProperty("email").GetString());
        foreach (Guid merchantId in new[] { second.Id, Guid.NewGuid() })
        {
            await PortalUser.AssertRefusedAsync(HttpStatusCode.NotFound, "MERCHANT_NOT_FOUND",
                await ana.TryGetAsync($"portal/merchants/{merchantId}/members"));
        }

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Forbidden, "FORBIDDEN", await ana.TryGetAsync("admin/users"));
    }

    [Fact]
    public async Task Staff_see_the_members_and_control_the_applications_of_any_merchant_as_their_role_allows()
    {
        await using PortalTester portal = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await portal.Harness.CreateMerchantAsync("Merchant");
        PortalUser owner = await portal.AddMemberAsync(merchant, "owner@example.com", "OWNER");
        PortalUser operations = await portal.AddStaffAsync("ops@alvor.test", "OPERATIONS");
        PortalUser support = await portal.AddStaffAsync("support@alvor.test", "SUPPORT");
        string members = $"admin/merchants/{merchant.Id}/members";
        string status = $"admin/applications/{merchant.ApplicationId}/status";
        using HttpClient application = PlatformHarness.CreateClient(portal.Api, merchant.Credential.Key);

        Assert.Equal("owner@example.com",
            Assert.Single((await support.GetAsync(members)).EnumerateArray()).GetProperty("email").GetString());
        await PortalUser.AssertRefusedAsync(HttpStatusCode.Forbidden, "FORBIDDEN", await owner.TryGetAsync(members));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Forbidden, "FORBIDDEN", await owner.PutAsync(status, new { Status = "DISABLED" }));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Forbidden, "FORBIDDEN", await support.PutAsync(status, new { Status = "DISABLED" }));
        await PortalUser.ReadAsync(await operations.PutAsync(status, new { Status = "DISABLED" }));

        await PortalUser.AssertRefusedAsync(HttpStatusCode.Unauthorized, "UNAUTHENTICATED", await application.GetAsync(
            "/api/v1/applications/current", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task An_api_key_does_not_open_the_portal_and_a_session_does_not_open_the_merchant_api()
    {
        await using PortalTester portal = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await portal.Harness.CreateMerchantAsync("Merchant");
        PortalUser ana = await portal.AddMemberAsync(merchant, "ana@example.com", "OWNER");
        using HttpClient application = PlatformHarness.CreateClient(portal.Api, merchant.Credential.Key);

        await PortalUser.AssertRefusedAsync(HttpStatusCode.Unauthorized, "UNAUTHENTICATED", await application.GetAsync(
            $"/api/v1/portal/merchants/{merchant.Id}/members", TestContext.Current.CancellationToken));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized, "UNAUTHENTICATED", await ana.TryGetAsync("applications/current"));
    }

    [Fact]
    public async Task Roles_limit_what_members_may_do()
    {
        await using PortalTester portal = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await portal.Harness.CreateMerchantAsync("Merchant");
        string path = $"portal/merchants/{merchant.Id}/members";
        PortalUser owner = await portal.AddMemberAsync(merchant, "owner@example.com", "OWNER");
        await PortalUser.ReadAsync(
            await owner.PostAsync(path, new { Name = "Admin", Email = "admin@example.com", Role = "ADMINISTRATOR" }));
        PortalUser administrator = await portal.JoinAsync("admin@example.com");
        await PortalUser.ReadAsync(
            await administrator.PostAsync(path, new { Name = "Viewer", Email = "viewer@example.com", Role = "VIEWER" }));
        PortalUser viewer = await portal.JoinAsync("viewer@example.com");

        await PortalUser.AssertRefusedAsync(HttpStatusCode.Forbidden, "FORBIDDEN", await viewer.TryGetAsync(path));
        await PortalUser.AssertRefusedAsync(HttpStatusCode.Forbidden, "OWNER_REQUIRED",
            await administrator.PostAsync(path, new { Name = "X", Email = "x@example.com", Role = "OWNER" }));

        JsonElement members = await owner.GetAsync(path);
        Dictionary<string, Guid> ids = members.EnumerateArray().ToDictionary(
            member => member.GetProperty("email").GetString()!, member => member.GetProperty("userId").GetGuid());
        await PortalUser.AssertRefusedAsync(HttpStatusCode.UnprocessableEntity, "LAST_OWNER",
            await owner.PutAsync($"{path}/{ids["owner@example.com"]}", new { Role = "VIEWER" }));
        await PortalUser.ReadAsync(await owner.DeleteAsync($"{path}/{ids["admin@example.com"]}"));

        // The very next request is refused, although the session is still open.
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.NotFound, "MERCHANT_NOT_FOUND", await administrator.TryGetAsync(path));
    }

    [Fact]
    public async Task Staff_manage_users_and_disabling_ends_sessions()
    {
        await using PortalTester portal = await PortalTester.StartAsync(containers);
        PortalUser administrator = await portal.AddStaffAsync("admin@example.com", "ADMINISTRATOR");
        PortalUser support = await portal.AddStaffAsync("support@example.com", "SUPPORT");

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Forbidden, "FORBIDDEN", await support.TryGetAsync("admin/users"));
        JsonElement users = (await administrator.GetAsync("admin/users?limit=1")).GetProperty("items");
        JsonElement newest = Assert.Single(users.EnumerateArray());
        Assert.Equal("support@example.com", newest.GetProperty("email").GetString());
        Guid supportId = newest.GetProperty("id").GetGuid();

        await PortalUser.ReadAsync(
            await administrator.PutAsync($"admin/users/{supportId}/status", new { Status = "DISABLED" }));

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized, "UNAUTHENTICATED", await support.TryGetAsync("auth/session"));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized, "SIGN_IN_FAILED", await support.EnterPasswordAsync());
    }

    [Fact]
    public async Task Every_portal_and_admin_endpoint_names_a_permission()
    {
        await using PortalTester portal = await PortalTester.StartAsync(containers);
        IEnumerable<FastEndpoints.EndpointDefinition> endpoints =
            ((IEnumerable<Microsoft.AspNetCore.Routing.EndpointDataSource>)portal.Api.Services
                .GetService(typeof(IEnumerable<Microsoft.AspNetCore.Routing.EndpointDataSource>))!)
            .SelectMany(source => source.Endpoints)
            .Select(endpoint => endpoint.Metadata.GetMetadata<FastEndpoints.EndpointDefinition>())
            .OfType<FastEndpoints.EndpointDefinition>()
            .Where(definition => definition.Routes.Any(route =>
                route.Contains("portal/merchants/", StringComparison.Ordinal)
                || route.Contains("admin/", StringComparison.Ordinal)))
            .Distinct();

        Assert.NotEmpty(endpoints);
        Assert.All(endpoints, definition => Assert.True(
            definition.AllowedPermissions is { Count: > 0 }, $"{definition.Routes[0]} has no permission."));
    }
}
