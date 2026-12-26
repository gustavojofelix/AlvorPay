using System.Net;
using System.Text.Json;
using AlvorPay.IntegrationTests.Platform;
using AlvorPay.IntegrationTests.Support;

namespace AlvorPay.IntegrationTests.Identity;

public sealed class SignInTests(Containers containers)
{
    [Fact]
    public async Task An_invited_person_chooses_a_password_sets_up_a_second_factor_and_signs_in_and_out()
    {
        await using PortalTester portal = await PortalTester.StartAsync(containers);
        PortalUser ana = await portal.AddMemberAsync(
            await portal.Harness.CreateMerchantAsync("Merchant"), "ana@example.com", "OWNER");

        JsonElement session = await ana.GetAsync("auth/session");
        Assert.Equal("ana@example.com", session.GetProperty("user").GetProperty("email").GetString());
        Assert.True(session.GetProperty("user").GetProperty("isEmailVerified").GetBoolean());
        Assert.Equal("OWNER", Assert.Single(session.GetProperty("memberships").EnumerateArray())
            .GetProperty("role").GetString());
        string cookie = ana.Browser.Cookies["__Host-alvorpay-session"];

        await PortalUser.ReadAsync(await ana.PostAsync("auth/sign-out"));

        // A copy of the cookie is useless too.
        ana.Browser.Cookies["__Host-alvorpay-session"] = cookie;
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized, "UNAUTHENTICATED", await ana.TryGetAsync("auth/session"));
    }

    [Fact]
    public async Task The_session_cookie_is_protected_and_a_password_alone_opens_nothing()
    {
        await using PortalTester portal = await PortalTester.StartAsync(containers);
        PortalUser ana = await portal.AddStaffAsync("ana@example.com", "ADMINISTRATOR");
        await ana.EnterPasswordAsync();

        string cookie = Assert.Single(
            ana.Browser.LastSetCookies, value => value.StartsWith("__Host-alvorpay-session", StringComparison.Ordinal));
        foreach (string attribute in new[] { "httponly", "secure", "samesite=strict", "path=/" })
        {
            Assert.Contains(attribute, cookie, StringComparison.OrdinalIgnoreCase);
        }

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized, "SECOND_FACTOR_REQUIRED", await ana.TryGetAsync("auth/session"));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized, "SECOND_FACTOR_REQUIRED", await ana.TryGetAsync("admin/users"));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized, "CODE_INVALID", await ana.PostAsync("auth/second-factor", new { Code = "x" }));
    }

    [Fact]
    public async Task Unknown_wrong_and_locked_accounts_get_the_same_answer()
    {
        await using PortalTester portal = await PortalTester.StartAsync(containers);
        PortalUser ana = await portal.AddStaffAsync("ana@example.com", "SUPPORT");
        using PortalUser stranger = portal.OpenBrowser("nobody@example.com");
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized, "SIGN_IN_FAILED", await stranger.EnterPasswordAsync());

        for (int attempt = 0; attempt < 5; attempt++)
        {
            await PortalUser.AssertRefusedAsync(
                HttpStatusCode.Unauthorized, "SIGN_IN_FAILED", await ana.EnterPasswordAsync("wrong password"));
        }

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized, "SIGN_IN_FAILED", await ana.EnterPasswordAsync());
    }

    [Fact]
    public async Task A_recovery_code_replaces_the_app_once()
    {
        await using PortalTester portal = await PortalTester.StartAsync(containers);
        PortalUser ana = await portal.AddStaffAsync("ana@example.com", "SUPPORT");
        string code = ana.RecoveryCodes[0];

        await PortalUser.ReadAsync(await ana.EnterPasswordAsync());
        await PortalUser.ReadAsync(await ana.PostAsync("auth/second-factor", new { code }));
        await PortalUser.ReadAsync(await ana.EnterPasswordAsync());

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized, "CODE_INVALID", await ana.PostAsync("auth/second-factor", new { code }));
    }

    [Fact]
    public async Task A_password_reset_works_once_and_ends_every_session()
    {
        await using PortalTester portal = await PortalTester.StartAsync(containers);
        PortalUser ana = await portal.AddStaffAsync("ana@example.com", "SUPPORT");
        using PortalUser visitor = portal.OpenBrowser("ana@example.com");
        await PortalUser.ReadAsync(await visitor.PostAsync("auth/password-reset-requests", new { ana.Email }));
        await PortalUser.ReadAsync(
            await visitor.PostAsync("auth/password-reset-requests", new { Email = "nobody@example.com" }));
        string token = await portal.GetEmailedTokenAsync(ana.Email);
        Assert.Equal(0, portal.Harness.Mailbox.CountFor("nobody@example.com"));

        await PortalUser.AssertRefusedAsync(HttpStatusCode.BadRequest, "PASSWORD_NOT_ACCEPTED",
            await visitor.PostAsync("auth/password-resets", new { token, Password = "short" }));
        await PortalUser.ReadAsync(
            await visitor.PostAsync("auth/password-resets", new { token, Password = "a different password" }));

        await PortalUser.AssertRefusedAsync(HttpStatusCode.UnprocessableEntity, "LINK_INVALID",
            await visitor.PostAsync("auth/password-resets", new { token, Password = "one more password" }));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized, "UNAUTHENTICATED", await ana.TryGetAsync("auth/session"));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized, "SIGN_IN_FAILED", await ana.EnterPasswordAsync());
        await ana.SignInAsync("a different password");
    }

    [Fact]
    public async Task Changing_the_password_ends_other_sessions_and_needs_the_old_one()
    {
        await using PortalTester portal = await PortalTester.StartAsync(containers);
        PortalUser ana = await portal.AddStaffAsync("ana@example.com", "SUPPORT");
        Dictionary<string, string> firstSession = new(ana.Browser.Cookies);
        await ana.SignInAsync();

        using HttpResponseMessage wrong = await ana.PutAsync(
            "auth/password", new { CurrentPassword = "wrong", NewPassword = "a different password" });
        Assert.False(wrong.IsSuccessStatusCode);
        await PortalUser.ReadAsync(await ana.PutAsync(
            "auth/password", new { CurrentPassword = PortalUser.Password, NewPassword = "a different password" }));

        await ana.GetAsync("auth/session");
        foreach ((string name, string value) in firstSession)
        {
            ana.Browser.Cookies[name] = value;
        }

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.Unauthorized, "UNAUTHENTICATED", await ana.TryGetAsync("auth/session"));
    }

    [Fact]
    public async Task Another_site_cannot_use_the_cookie_to_change_anything()
    {
        await using PortalTester portal = await PortalTester.StartAsync(containers);
        PortalUser ana = await portal.AddStaffAsync("ana@example.com", "SUPPORT");
        ana.Browser.SendsForgeryToken = false;

        await PortalUser.AssertRefusedAsync(HttpStatusCode.Forbidden, "FORGERY_TOKEN_INVALID",
            await ana.PutAsync("auth/profile", new { Name = "Mallory" }));
        ana.Browser.SendsForgeryToken = true;
        await PortalUser.ReadAsync(await ana.PutAsync("auth/profile", new { Name = "Ana Maria" }));

        JsonElement session = await ana.GetAsync("auth/session");
        Assert.Equal("Ana Maria", session.GetProperty("user").GetProperty("name").GetString());
    }

    [Fact]
    public async Task Invitations_lead_staff_and_merchants_to_their_own_portal()
    {
        await using PortalTester tester = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await tester.Harness.CreateMerchantAsync("Shop");
        await tester.Harness.RunAsync("invite-staff", "staff@alvor.test", "SUPPORT", "Staff");
        await tester.Harness.RunAsync("invite-member", merchant.Id.ToString(), "ana@shop.test", "OWNER", "Ana");

        await tester.SendEmailsAsync();

        Assert.Contains(
            "https://admin.test/accept-invitation?", tester.Harness.Mailbox.GetBody("staff@alvor.test"), StringComparison.Ordinal);
        Assert.Contains(
            "https://portal.test/accept-invitation?", tester.Harness.Mailbox.GetBody("ana@shop.test"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Guessing_is_limited_by_address()
    {
        await using PortalTester portal =
            await PortalTester.StartAsync(containers, ("RateLimits:StrictRequestsPerAddress", "3"));
        using PortalUser stranger = portal.OpenBrowser("nobody@example.com");
        for (int attempt = 0; attempt < 3; attempt++)
        {
            await PortalUser.AssertRefusedAsync(
                HttpStatusCode.Unauthorized, "SIGN_IN_FAILED", await stranger.EnterPasswordAsync());
        }

        using HttpResponseMessage response = await stranger.EnterPasswordAsync();
        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
    }
}
