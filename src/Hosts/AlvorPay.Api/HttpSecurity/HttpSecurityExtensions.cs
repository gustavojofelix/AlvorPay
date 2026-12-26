using System.Net;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using Microsoft.AspNetCore.HttpOverrides;
using IPNetwork = System.Net.IPNetwork;

namespace AlvorPay.Api.HttpSecurity;

internal static class HttpSecurityExtensions
{
    public const string TrustedProxiesKey = "TrustedProxies";

    /// <summary>No request of this API needs more. Endpoints for outsiders have smaller limits of their own.</summary>
    public const long MaxRequestBytes = 1024 * 1024;

    private static readonly Error HttpsRequired = new(
        "HTTPS_REQUIRED", "Use https. Replace any key that was sent without it.", ErrorType.Validation);

    /// <summary>
    /// Believes the client's address and scheme only when a listed proxy reports them. Rate limits and the audit
    /// log depend on the address, so a client must not be able to choose it.
    /// </summary>
    public static IServiceCollection AddTrustedProxies(this IServiceCollection services, IConfiguration configuration)
    {
        IPNetwork[] networks = [.. Parse(configuration.GetSection(TrustedProxiesKey).Get<string[]>() ?? [])];
        return services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = networks.Length == 0
                ? ForwardedHeaders.None
                : ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownProxies.Clear();
            options.KnownIPNetworks.Clear();
            foreach (IPNetwork network in networks)
            {
                options.KnownIPNetworks.Add(network);
            }
        });
    }

    /// <summary>
    /// Protects the answers in a browser. The API sends no CORS headers, because the portals share its origin, so
    /// a page of another origin cannot read anything.
    /// </summary>
    public static WebApplication UseHttpSecurity(this WebApplication app)
    {
        app.UseForwardedHeaders();
        app.Use((context, next) =>
        {
            context.Response.OnStarting(() =>
            {
                IHeaderDictionary headers = context.Response.Headers;
                headers.XContentTypeOptions = "nosniff";
                headers.ContentSecurityPolicy = "default-src 'none'; frame-ancestors 'none'";
                headers["Referrer-Policy"] = "no-referrer";
                headers.CacheControl = "no-store";
                return Task.CompletedTask;
            });
            return next(context);
        });

        if (app.Environment.IsProduction())
        {
            app.UseHsts();
            app.Use((context, next) => context.Request.IsHttps || context.Request.Path.StartsWithSegments("/health")
                ? next(context)
                : HttpsRequired.ToHttpResult().ExecuteAsync(context));
        }

        return app;
    }

    private static IEnumerable<IPNetwork> Parse(IEnumerable<string> values)
    {
        foreach (string value in values)
        {
            if (IPNetwork.TryParse(value, out IPNetwork network))
            {
                yield return network;
            }
            else if (IPAddress.TryParse(value, out IPAddress? address))
            {
                yield return new IPNetwork(address, address.GetAddressBytes().Length * 8);
            }
            else
            {
                throw new InvalidOperationException(
                    $"'{value}' in {TrustedProxiesKey} is neither an address nor a network such as 10.0.0.0/8.");
            }
        }
    }
}
