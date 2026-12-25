extern alias worker;

using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;

namespace AlvorPay.HostTests;

public sealed class WorkerTests
{
    [Fact]
    public async Task The_worker_is_live_but_not_ready_without_its_dependencies()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        using WebApplicationFactory<worker::Program> factory = Create(password: "x");
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage live = await client.GetAsync("/health/live", cancellationToken);
        using HttpResponseMessage ready = await client.GetAsync("/health/ready", cancellationToken);

        Assert.Equal(HttpStatusCode.OK, live.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, ready.StatusCode);
    }

    [Fact]
    public void The_worker_refuses_to_start_without_a_broker_password()
    {
        using WebApplicationFactory<worker::Program> factory = Create(password: string.Empty);

        OptionsValidationException exception =
            Assert.Throws<OptionsValidationException>(() => factory.CreateClient());

        Assert.Contains("Password", exception.Message, StringComparison.Ordinal);
    }

    private static WebApplicationFactory<worker::Program> Create(string password) =>
        new WebApplicationFactory<worker::Program>().WithWebHostBuilder(builder => builder
            .UseSetting("ConnectionStrings:AlvorPay", ApiFactory.UnreachableDatabase)
            .UseSetting("RabbitMq:HostName", "127.0.0.1")
            .UseSetting("RabbitMq:Port", "1")
            .UseSetting("RabbitMq:UserName", "x")
            .UseSetting("RabbitMq:Password", password));
}
