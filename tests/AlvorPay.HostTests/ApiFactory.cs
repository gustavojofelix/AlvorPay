extern alias api;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.HostTests;

/// <summary>The real API host, plus paths that fail on purpose. Its database address refuses connections.</summary>
public sealed class ApiFactory : WebApplicationFactory<api::Program>
{
    public const string SecretDetail = "secret-internal-detail";
    public const string UnreachableDatabase = "Host=127.0.0.1;Port=1;Username=x;Password=x;Timeout=2";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:AlvorPay", UnreachableDatabase);
        builder.UseSetting("ApiCredentials:Environment", "Sandbox");
        builder.UseIdentitySettings();
        builder.UseWebhookSettings();
        builder.ConfigureTestServices(services => services.AddSingleton<IStartupFilter, FailingPaths>());
    }

    private sealed class FailingPaths : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            next(app);
            app.Run(context => context.Request.Path.Value switch
            {
                "/fail" => throw new InvalidOperationException(SecretDetail),
                "/bad-request" => throw new BadHttpRequestException(SecretDetail),
                _ => SetNotFound(context),
            });
        };

        private static Task SetNotFound(HttpContext context)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return Task.CompletedTask;
        }
    }
}
