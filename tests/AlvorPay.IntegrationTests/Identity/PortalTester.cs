extern alias api;

using AlvorPay.IntegrationTests.Platform;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Identity.Infrastructure.Email;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.IntegrationTests.Identity;

/// <summary>The platform with a running API, and people who use the portal.</summary>
public sealed class PortalTester : IAsyncDisposable
{
    private readonly List<PortalUser> _users = [];

    private PortalTester(PlatformHarness harness, WebApplicationFactory<api::Program> api)
    {
        Harness = harness;
        Api = api;
    }

    public PlatformHarness Harness { get; }

    public WebApplicationFactory<api::Program> Api { get; }

    public static async Task<PortalTester> StartAsync(
        Containers containers,
        params (string Key, string Value)[] settings)
    {
        PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        return new PortalTester(harness, harness.StartApi(settings));
    }

    /// <summary>Adds people to a platform that is running already, which the caller also disposes.</summary>
    public static PortalTester On(PlatformHarness harness, WebApplicationFactory<api::Program> api) => new(harness, api);

    public PortalUser OpenBrowser(string email)
    {
        BrowserHandler browser = new();
        PortalUser user = new(Api.CreateDefaultClient(new Uri("https://localhost"), browser), browser, email);
        _users.Add(user);
        return user;
    }

    /// <summary>Invites someone, accepts the invitation and signs in.</summary>
    public async Task<PortalUser> AddMemberAsync(TestMerchant merchant, string email, string role)
    {
        await Harness.RunAsync("invite-member", merchant.Id.ToString(), email, role, email.Split('@')[0]);
        return await JoinAsync(email);
    }

    public async Task<PortalUser> AddStaffAsync(string email, string role)
    {
        await Harness.RunAsync("invite-staff", email, role, email.Split('@')[0]);
        return await JoinAsync(email);
    }

    public async Task<PortalUser> JoinAsync(string email)
    {
        PortalUser user = OpenBrowser(email);
        await PortalUser.ReadAsync(await user.PostAsync(
            "auth/invitations/accept", new { Token = await GetEmailedTokenAsync(email), PortalUser.Password }));
        await user.SignInAsync();
        return user;
    }

    /// <summary>Sends every due email, as the worker would, and returns the token in the latest one.</summary>
    public async Task<string> GetEmailedTokenAsync(string email)
    {
        await SendEmailsAsync();
        return Harness.Mailbox.GetToken(email);
    }

    public async Task SendEmailsAsync()
    {
        Harness.Time.Advance(TimeSpan.FromSeconds(1));
        while (await Harness.Services.GetRequiredService<EmailLinkProcessor>()
            .ProcessNextAsync(TestContext.Current.CancellationToken))
        {
        }
    }

    public async ValueTask DisposeAsync()
    {
        _users.ForEach(user => user.Dispose());
        await Harness.DisposeAsync();
    }
}
