extern alias api;

using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;

namespace AlvorPay.HostTests;

public sealed class ApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("/api/v1/unknown", HttpStatusCode.NotFound, "NOT_FOUND")]
    [InlineData("/fail", HttpStatusCode.InternalServerError, "INTERNAL_ERROR")]
    [InlineData("/bad-request", HttpStatusCode.BadRequest, "BAD_REQUEST")]
    public async Task Errors_use_problem_details_without_internal_detail(
        string path,
        HttpStatusCode status,
        string code)
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        using HttpClient client = factory.CreateClient();
        using HttpRequestMessage request = new(HttpMethod.Get, path);
        request.Headers.Add("traceparent", "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01");

        using HttpResponseMessage response = await client.SendAsync(request, cancellationToken);
        string body = await response.Content.ReadAsStringAsync(cancellationToken);
        JsonElement problem = JsonDocument.Parse(body).RootElement;

        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal((int)status, problem.GetProperty("status").GetInt32());
        Assert.Equal(code, problem.GetProperty("code").GetString());
        Assert.Equal("4bf92f3577b34da6a3ce929d0e0e4736", problem.GetProperty("traceId").GetString());
        Assert.DoesNotContain(ApiFactory.SecretDetail, body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_api_is_live_but_not_ready_without_its_database()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage live = await client.GetAsync("/health/live", cancellationToken);
        using HttpResponseMessage ready = await client.GetAsync("/health/ready", cancellationToken);

        Assert.Equal(HttpStatusCode.OK, live.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, ready.StatusCode);
        Assert.Equal("Unhealthy", await ready.Content.ReadAsStringAsync(cancellationToken));
    }

    [Fact]
    public void The_api_refuses_to_start_without_a_connection_string()
    {
        using WebApplicationFactory<api::Program> unconfigured = new WebApplicationFactory<api::Program>()
            .WithWebHostBuilder(builder => builder.UseSetting("ConnectionStrings:AlvorPay", string.Empty));

        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() => unconfigured.CreateClient());

        Assert.Contains("ConnectionStrings:AlvorPay", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void The_api_refuses_to_start_without_knowing_which_keys_to_accept()
    {
        using WebApplicationFactory<api::Program> unconfigured = new WebApplicationFactory<api::Program>()
            .WithWebHostBuilder(builder => builder
                .UseIdentitySettings()
                .UseWebhookSettings()
                .UseSetting("ConnectionStrings:AlvorPay", ApiFactory.UnreachableDatabase));

        OptionsValidationException exception =
            Assert.Throws<OptionsValidationException>(() => unconfigured.CreateClient());

        Assert.Contains("Environment", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Production", "Sandbox")]
    [InlineData("Development", "Live")]
    public void The_mock_provider_is_refused_where_real_money_moves(string environment, string keys)
    {
        using WebApplicationFactory<api::Program> unsafeHost = new WebApplicationFactory<api::Program>()
            .WithWebHostBuilder(builder => builder
                .UseEnvironment(environment)
                .UseIdentitySettings()
                .UseSetting("ConnectionStrings:AlvorPay", ApiFactory.UnreachableDatabase)
                .UseSetting("ApiCredentials:Environment", keys)
                .UseSetting("Providers:EnableMock", "true"));

        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() => unsafeHost.CreateClient());

        Assert.Contains("mock provider", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Production_refuses_to_start_without_a_second_factor()
    {
        using WebApplicationFactory<api::Program> unsafeHost = new WebApplicationFactory<api::Program>()
            .WithWebHostBuilder(builder => builder
                .UseEnvironment("Production")
                .UseIdentitySettings()
                .UseSetting("ConnectionStrings:AlvorPay", ApiFactory.UnreachableDatabase)
                .UseSetting("ApiCredentials:Environment", "Live")
                .UseSetting("Identity:RequireSecondFactor", "false"));

        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() => unsafeHost.CreateClient());

        Assert.Contains("RequireSecondFactor", exception.Message, StringComparison.Ordinal);
    }
}
