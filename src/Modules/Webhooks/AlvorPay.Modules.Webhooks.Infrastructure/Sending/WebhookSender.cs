using System.Diagnostics;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using AlvorPay.Modules.Webhooks.Application;
using AlvorPay.Modules.Webhooks.Application.Delivery;
using AlvorPay.Modules.Webhooks.Domain;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Sending;

/// <summary>Signs and sends one delivery attempt. Every failure becomes a result, never an exception.</summary>
public sealed partial class WebhookSender(
    HttpMessageHandler handler,
    ISecretProtector protector,
    WebhookOptions options,
    TimeProvider timeProvider,
    ILogger<WebhookSender> logger) : IDisposable
{
    private readonly HttpClient _client = new(handler) { Timeout = Timeout.InfiniteTimeSpan };

    public async Task<AttemptResult> SendAsync(DeliveryWork work, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(work);
        long started = Stopwatch.GetTimestamp();
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(options.Timeout);
        try
        {
            using HttpRequestMessage request = CreateRequest(work);
            using HttpResponseMessage response =
                await _client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
            TimeSpan duration = Stopwatch.GetElapsedTime(started);
            string? body = response.IsSuccessStatusCode ? null : await ReadStartAsync(response, timeout.Token);
            return new AttemptResult(duration, (int)response.StatusCode, body);
        }
#pragma warning disable CA1031 // Whatever went wrong, the delivery must be scheduled again.
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
#pragma warning restore CA1031
        {
            string error = Describe(exception);
            LogFailed(logger, exception, work.DeliveryId, error);
            return new AttemptResult(Stopwatch.GetElapsedTime(started), Error: error);
        }
    }

    public void Dispose() => _client.Dispose();

    private static string Describe(Exception exception) => exception switch
    {
        OperationCanceledException => "TIMEOUT",
        HttpRequestException { InnerException: BlockedAddressException } => "ADDRESS_NOT_ALLOWED",
        HttpRequestException => "CONNECTION_FAILED",
        _ => "INTERNAL_ERROR",
    };

    /// <summary>Reads a limited part of the body, which helps the merchant to find the fault.</summary>
    private static async Task<string?> ReadStartAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            await using Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            byte[] buffer = new byte[WebhookAttempt.MaxBodyLength];
            int length = await stream.ReadAtLeastAsync(
                buffer, buffer.Length, throwOnEndOfStream: false, cancellationToken);

            // PostgreSQL text cannot hold a null character.
            return Encoding.UTF8.GetString(buffer, 0, length).Replace('\0', ' ');
        }
        catch (Exception exception) when (exception is IOException or HttpRequestException or OperationCanceledException)
        {
            // The status already says that the delivery failed.
            return null;
        }
    }

    private HttpRequestMessage CreateRequest(DeliveryWork work)
    {
        long timestamp = timeProvider.GetUtcNow().ToUnixTimeSeconds();
        IEnumerable<string> secrets = work.Secrets.Select(secret => protector.Unprotect(
            secret.Id, new ProtectedSecret(secret.EncryptionKeyId, secret.EncryptedValue)));
        HttpRequestMessage request = new(HttpMethod.Post, work.Url)
        {
            Content = new ByteArrayContent(Encoding.UTF8.GetBytes(work.Payload)),
        };
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json", "utf-8");
        request.Headers.UserAgent.ParseAdd("AlvorPay-Webhooks/1");
        request.Headers.Add("AlvorPay-Event-Id", work.EventId.ToString());
        request.Headers.Add("AlvorPay-Timestamp", timestamp.ToString(CultureInfo.InvariantCulture));
        request.Headers.Add("AlvorPay-Signature", WebhookSigner.Sign(secrets, timestamp, work.Payload));
        return request;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Webhook delivery {Delivery} got no response: {Error}")]
    private static partial void LogFailed(ILogger logger, Exception exception, Guid delivery, string error);
}
