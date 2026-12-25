using System.Collections.Concurrent;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using AlvorPay.Modules.Webhooks.Application;
using AlvorPay.Modules.Webhooks.Infrastructure.Sending;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AlvorPay.IntegrationTests.Webhooks;

/// <summary>A merchant's HTTPS server, on this computer.</summary>
public sealed class WebhookReceiver : IAsyncDisposable
{
    private const string Host = "hooks.merchant.test";

    private readonly WebApplication _app;

    private WebhookReceiver(WebApplication app) => _app = app;

    public ConcurrentQueue<ReceivedWebhook> Received { get; } = new();

    public Func<HttpContext, Task> Respond { get; set; } = _ => Task.CompletedTask;

    public string Url => $"https://{Host}:{new Uri(_app.Services.GetRequiredService<IServer>()
        .Features.Get<IServerAddressesFeature>()!.Addresses.Single()).Port}/hooks";

    public static async Task<WebhookReceiver> StartAsync()
    {
        WebApplicationBuilder builder = WebApplication.CreateEmptyBuilder(new WebApplicationOptions());
        builder.WebHost.UseKestrelCore().UseKestrelHttpsConfiguration().ConfigureKestrel(options =>
            options.Listen(IPAddress.Loopback, 0, listen => listen.UseHttps(CreateCertificate())));
        WebhookReceiver receiver = new(builder.Build());
        receiver._app.Run(receiver.HandleAsync);
        await receiver._app.StartAsync();
        return receiver;
    }

    /// <summary>
    /// The production sender, except that every name leads to this computer and its certificate is trusted.
    /// </summary>
    public static WebhookSender CreateSender(IServiceProvider services)
    {
        SocketsHttpHandler handler =
            WebhookHttpHandler.Create((_, _) => Task.FromResult(new[] { IPAddress.Loopback }), _ => true);
        handler.SslOptions = new SslClientAuthenticationOptions
        {
#pragma warning disable CA5359 // The certificate belongs to this test.
            RemoteCertificateValidationCallback = (_, _, _, _) => true,
#pragma warning restore CA5359
        };
        return new WebhookSender(
            handler,
            services.GetRequiredService<ISecretProtector>(),
            services.GetRequiredService<WebhookOptions>(),
            services.GetRequiredService<TimeProvider>(),
            NullLogger<WebhookSender>.Instance);
    }

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    private static X509Certificate2 CreateCertificate()
    {
        using RSA key = RSA.Create(2048);
        CertificateRequest request = new($"CN={Host}", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using X509Certificate2 certificate =
            request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));

        // Windows can only serve a certificate whose key was imported.
        return X509CertificateLoader.LoadPkcs12(certificate.Export(X509ContentType.Pkcs12), password: null);
    }

    private async Task HandleAsync(HttpContext context)
    {
        using StreamReader reader = new(context.Request.Body);
        IHeaderDictionary headers = context.Request.Headers;
        Received.Enqueue(new ReceivedWebhook(
            context.Request.Path,
            await reader.ReadToEndAsync(context.RequestAborted),
            headers["AlvorPay-Event-Id"].ToString(),
            headers["AlvorPay-Timestamp"].ToString(),
            headers["AlvorPay-Signature"].ToString()));
        await Respond(context);
    }
}
