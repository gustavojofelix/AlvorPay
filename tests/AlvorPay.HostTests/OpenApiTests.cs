extern alias api;

using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AlvorPay.HostTests;

/// <summary>
/// The frontend generates its types from <c>docs/api/openapi.json</c>. After changing an endpoint, run this test
/// with <c>UPDATE_OPENAPI=true</c>, and then <c>npm run api:generate</c> in the frontend.
/// </summary>
public sealed class OpenApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true, NewLine = "\n" };

    [Fact]
    public async Task The_published_contract_matches_the_api()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        using WebApplicationFactory<api::Program> development =
            factory.WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
        using HttpClient client = development.CreateClient();

        JsonNode document = JsonNode.Parse(await client.GetStringAsync("/openapi/v1.json", cancellationToken))!;
        document.AsObject().Remove("servers");
        string current = document.ToJsonString(Indented) + "\n";
        string path = FindContract();
        if (Environment.GetEnvironmentVariable("UPDATE_OPENAPI") == "true")
        {
            await File.WriteAllTextAsync(path, current, cancellationToken);
        }

        string published = await File.ReadAllTextAsync(path, cancellationToken);
        Assert.True(
            published.ReplaceLineEndings("\n") == current,
            "docs/api/openapi.json is out of date. Run this test with UPDATE_OPENAPI=true.");
    }

    private static string FindContract()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "AlvorPay.slnx")))
        {
            directory = directory.Parent;
        }

        return Path.Combine(directory!.FullName, "docs", "api", "openapi.json");
    }
}
