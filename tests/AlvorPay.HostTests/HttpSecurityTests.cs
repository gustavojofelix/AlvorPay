extern alias api;

using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.HostTests;

public sealed class HttpSecurityTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("/health/live")]
    [InlineData("/api/v1/unknown")]
    [InlineData("/fail")]
    public async Task Every_answer_has_the_security_headers(string path)
    {
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage response = await client.GetAsync(path, Cancellation);

        Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
        Assert.Contains("frame-ancestors 'none'", Assert.Single(response.Headers.GetValues("Content-Security-Policy")));
        Assert.Equal("no-referrer", Assert.Single(response.Headers.GetValues("Referrer-Policy")));
        Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.False(response.Headers.Contains("Server"));
    }

    [Fact]
    public async Task A_page_of_another_origin_gets_no_permission()
    {
        using HttpClient client = factory.CreateClient();
        using HttpRequestMessage preflight = new(HttpMethod.Options, "/api/v1/payments");
        preflight.Headers.Add("Origin", "https://evil.example");
        preflight.Headers.Add("Access-Control-Request-Method", "POST");

        using HttpResponseMessage response = await client.SendAsync(preflight, Cancellation);

        Assert.DoesNotContain(
            response.Headers, header => header.Key.StartsWith("Access-Control-", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Production_refuses_requests_without_https()
    {
        using WebApplicationFactory<api::Program> production = StartProduction();
        using HttpClient plain = production.CreateClient();
        using HttpClient secure = production.CreateClient(
            new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://api.test") });

        using HttpResponseMessage refused = await plain.GetAsync("/api/v1/payments", Cancellation);
        using HttpResponseMessage health = await plain.GetAsync("/health/live", Cancellation);
        using HttpResponseMessage unauthenticated = await secure.GetAsync("/api/v1/payments", Cancellation);
        JsonElement problem = JsonDocument.Parse(await refused.Content.ReadAsStringAsync(Cancellation)).RootElement;

        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        Assert.Equal("HTTPS_REQUIRED", problem.GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.True(unauthenticated.Headers.Contains("Strict-Transport-Security"));
    }

    /// <summary>Otherwise anyone could pretend to use https, or to have another address.</summary>
    [Theory]
    [InlineData("203.0.113.9", HttpStatusCode.BadRequest)]
    [InlineData("10.1.2.3", HttpStatusCode.Unauthorized)]
    public async Task Forwarded_headers_count_only_from_a_trusted_proxy(string sender, HttpStatusCode expected)
    {
        using WebApplicationFactory<api::Program> production = StartProduction(sender: sender);
        using HttpClient client = production.CreateClient();
        client.DefaultRequestHeaders.Add("X-Forwarded-Proto", "https");
        client.DefaultRequestHeaders.Add("X-Forwarded-For", "203.0.113.5");

        using HttpResponseMessage response = await client.GetAsync("/api/v1/payments", Cancellation);

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public void A_wrong_proxy_address_stops_the_start()
    {
        using WebApplicationFactory<api::Program> production = StartProduction("nginx");

        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() => production.CreateClient());

        Assert.Contains("TrustedProxies", exception.Message, StringComparison.Ordinal);
    }

    private static WebApplicationFactory<api::Program> StartProduction(
        string proxy = "10.0.0.0/8",
        string sender = "127.0.0.1") =>
        new WebApplicationFactory<api::Program>().WithWebHostBuilder(builder => builder
            .UseEnvironment("Production")
            .UseIdentitySettings()
            .UseWebhookSettings()
            .UseSetting("ConnectionStrings:AlvorPay", ApiFactory.UnreachableDatabase)
            .UseSetting("ApiCredentials:Environment", "Live")
            .UseSetting("TrustedProxies:0", proxy)
            .ConfigureTestServices(services => services.AddSingleton<IStartupFilter>(new Sender(sender))));

    /// <summary>The test server has no network, so requests get the address of a sender here.</summary>
    private sealed class Sender(string address) : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use((context, following) =>
            {
                context.Connection.RemoteIpAddress = IPAddress.Parse(address);
                return following(context);
            });
            next(app);
        };
    }
}
