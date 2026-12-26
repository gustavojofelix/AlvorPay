extern alias api;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Merchants.Application.Credentials;
using AlvorPay.Modules.Merchants.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.IntegrationTests.Platform;

public sealed class ApiAccessTests(Containers containers)
{
    private const string Path = "/api/v1/applications/current";

    // What a person needs before they are signed in. Each of them has the strict rate limit.
    private static readonly string[] Public =
    [
        "api/v1/auth/sign-in", "api/v1/auth/invitations/accept", "api/v1/auth/password-reset-requests",
        "api/v1/auth/password-resets", "api/v1/auth/email-verifications",
        "api/v1/checkout/sessions/{id:guid}/payments",
    ];

    // Called without a key by customers and providers, often many behind one address.
    private static readonly string[] PublicWithoutSignIn =
    [
        "api/v1/checkout/sessions/{id:guid}",
        "api/v1/provider-callbacks/{provider}",
        // Says only whether payments are simulated, which a customer must see before paying.
        "api/v1/environment",
    ];

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Each_key_reaches_only_its_own_application()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        TestMerchant first = await harness.CreateMerchantAsync("First");
        TestMerchant second = await harness.CreateMerchantAsync("Second");
        WebApplicationFactory<api::Program> api = harness.StartApi();

        foreach ((TestMerchant merchant, string name) in new[] { (first, "First"), (second, "Second") })
        {
            using HttpClient client = PlatformHarness.CreateClient(api, merchant.Credential.Key);
            JsonElement body = await client.GetFromJsonAsync<JsonElement>(Path, Cancellation);

            Assert.Equal(merchant.ApplicationId, body.GetProperty("id").GetGuid());
            Assert.Equal($"{name} app", body.GetProperty("name").GetString());
            Assert.Equal(merchant.Id, body.GetProperty("merchant").GetProperty("id").GetGuid());
            Assert.Equal("ACTIVE", body.GetProperty("merchant").GetProperty("status").GetString());
        }
    }

    [Fact]
    public async Task Every_kind_of_invalid_key_gets_the_same_answer()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        TestMerchant merchant = await harness.CreateMerchantAsync("Merchant");
        TestCredential revoked = await harness.IssueAsync(merchant.ApplicationId.ToString());
        await harness.RunAsync("revoke-credential", merchant.ApplicationId.ToString(), revoked.Id);
        WebApplicationFactory<api::Program> api = harness.StartApi();
        string valid = merchant.Credential.Key;
        string wrongSecret = valid[..^1] + (valid[^1] == '0' ? '1' : '0');
        string?[] keys =
        [
            null,
            "nonsense",
            wrongSecret,
            revoked.Key,
            valid.Replace("sandbox", "live", StringComparison.Ordinal),
            ApiKey.Generate(CredentialEnvironment.Sandbox).Reveal(),
        ];

        foreach (string? key in keys)
        {
            using HttpClient client = PlatformHarness.CreateClient(api, key);
            using HttpResponseMessage response = await client.GetAsync(Path, Cancellation);
            JsonElement problem = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Equal("Bearer", response.Headers.WwwAuthenticate.ToString());
            Assert.Equal("UNAUTHENTICATED", problem.GetProperty("code").GetString());
            Assert.False(problem.TryGetProperty("detail", out _));
        }
    }

    [Fact]
    public async Task A_sandbox_key_is_refused_by_a_live_deployment()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        TestMerchant merchant = await harness.CreateMerchantAsync("Merchant");
        using HttpClient client = PlatformHarness.CreateClient(
            harness.StartApi(
                ("ApiCredentials:Environment", "Live"),
                ("Providers:EnableMock", "false"),
                ("Providers:Routes:MPESA", ""),
                ("Providers:Routes:EMOLA", "")),
            merchant.Credential.Key);

        using HttpResponseMessage response = await client.GetAsync(Path, Cancellation);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Revoking_and_suspending_take_effect_on_the_next_request()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        TestMerchant merchant = await harness.CreateMerchantAsync("Merchant");
        using HttpClient client = PlatformHarness.CreateClient(harness.StartApi(), merchant.Credential.Key);

        await harness.RunAsync("suspend-merchant", merchant.Id.ToString());
        JsonElement suspended = await client.GetFromJsonAsync<JsonElement>(Path, Cancellation);
        await harness.RunAsync("revoke-credential", merchant.ApplicationId.ToString(), merchant.Credential.Id);
        using HttpResponseMessage revoked = await client.GetAsync(Path, Cancellation);

        Assert.Equal("SUSPENDED", suspended.GetProperty("merchant").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Unauthorized, revoked.StatusCode);
    }

    [Fact]
    public async Task One_application_reaching_its_limit_does_not_affect_another()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        TestMerchant busy = await harness.CreateMerchantAsync("Busy");
        TestMerchant quiet = await harness.CreateMerchantAsync("Quiet");
        WebApplicationFactory<api::Program> api = harness.StartApi(
            ("RateLimits:RequestsPerApplication", "2"), ("RateLimits:AnonymousRequestsPerAddress", "1"));
        using HttpClient busyClient = PlatformHarness.CreateClient(api, busy.Credential.Key);
        using HttpClient quietClient = PlatformHarness.CreateClient(api, quiet.Credential.Key);
        using HttpClient anonymous = PlatformHarness.CreateClient(api, "nonsense");

        // The window may turn during the test, so send enough requests to exceed the limit in either window.
        List<HttpStatusCode> busyCodes = await SendAsync(busyClient, 6);
        List<HttpStatusCode> anonymousCodes = await SendAsync(anonymous, 4);
        using HttpResponseMessage quietResponse = await quietClient.GetAsync(Path, Cancellation);
        using HttpResponseMessage health = await anonymous.GetAsync("/health/live", Cancellation);

        Assert.Equal(HttpStatusCode.OK, busyCodes[0]);
        Assert.Contains(HttpStatusCode.TooManyRequests, busyCodes);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousCodes[0]);
        Assert.Contains(HttpStatusCode.TooManyRequests, anonymousCodes);
        Assert.Equal(HttpStatusCode.OK, quietResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
    }

    [Fact]
    public async Task Every_api_endpoint_requires_authentication_unless_it_is_listed()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        IEnumerable<RouteEndpoint> endpoints = harness.StartApi().Services
            .GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .Where(endpoint => endpoint.RoutePattern.RawText!.TrimStart('/')
                .StartsWith("api/", StringComparison.Ordinal))
            .ToList();

        Assert.NotEmpty(endpoints);
        Assert.All(endpoints, endpoint =>
        {
            if (Public.Contains(endpoint.RoutePattern.RawText!.TrimStart('/')))
            {
                Assert.NotNull(endpoint.Metadata.GetMetadata<StrictRateLimitAttribute>());
                return;
            }

            if (PublicWithoutSignIn.Contains(endpoint.RoutePattern.RawText!.TrimStart('/')))
            {
                Assert.NotNull(endpoint.Metadata.GetMetadata<PublicRateLimitAttribute>());
                return;
            }

            Assert.NotEmpty(endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>());
            Assert.Null(endpoint.Metadata.GetMetadata<IAllowAnonymous>());
        });
    }

    [Fact]
    public async Task The_api_description_covers_the_endpoint_and_its_authentication()
    {
        await using PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        using HttpClient client = PlatformHarness.CreateClient(harness.StartApi(("environment", "Development")), null);

        JsonElement document = await client.GetFromJsonAsync<JsonElement>("/openapi/v1.json", Cancellation);

        JsonElement operation = document.GetProperty("paths").GetProperty(Path).GetProperty("get");
        Assert.True(operation.GetProperty("security").GetArrayLength() > 0);
        Assert.Equal(
            "bearer",
            document.GetProperty("components").GetProperty("securitySchemes").GetProperty("ApiKey")
                .GetProperty("scheme").GetString());
    }

    private static async Task<List<HttpStatusCode>> SendAsync(HttpClient client, int count)
    {
        List<HttpStatusCode> codes = [];
        for (int i = 0; i < count; i++)
        {
            using HttpResponseMessage response = await client.GetAsync(Path, Cancellation);
            codes.Add(response.StatusCode);
            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                Assert.NotNull(response.Headers.RetryAfter);
                JsonElement problem = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
                Assert.Equal("RATE_LIMITED", problem.GetProperty("code").GetString());
            }
        }

        return codes;
    }
}
