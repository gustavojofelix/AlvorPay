using System.Net.Http.Headers;
using AlvorPay.Modules.Providers.Contracts;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Providers.Infrastructure.Mock;

/// <summary>Sends the mock's callbacks. One that fails is not repeated, which status queries must make up for.</summary>
public sealed partial class MockCallbackSender(
    HttpMessageHandler handler,
    MockOptions options,
    TimeProvider timeProvider,
    ILogger<MockCallbackSender> logger) : IDisposable
{
    private readonly HttpClient _client = new(handler) { Timeout = TimeSpan.FromSeconds(10) };

    /// <param name="reference">The submission it is about.</param>
    /// <param name="result">What to say.</param>
    /// <param name="copies">More than one simulates a provider that repeats itself.</param>
    /// <param name="isValid">False simulates someone who does not know the secret.</param>
    public async Task SendAsync(string reference, ProviderResult result, int copies, bool isValid)
    {
        string secret = isValid ? options.CallbackSecret : $"wrong-{options.CallbackSecret}";
        string eventId = Guid.CreateVersion7().ToString("N");
        for (int copy = 0; copy < copies; copy++)
        {
            (string timestamp, string signature, byte[] body) =
                MockCallbacks.Write(secret, eventId, reference, result, timeProvider.GetUtcNow());
            using HttpRequestMessage request = new(HttpMethod.Post, options.CallbackUrl)
            {
                Content = new ByteArrayContent(body),
            };
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            request.Headers.Add(MockCallbacks.TimestampHeader, timestamp);
            request.Headers.Add(MockCallbacks.SignatureHeader, signature);
            try
            {
                using HttpResponseMessage response = await _client.SendAsync(request);
                LogSent(logger, reference, (int)response.StatusCode);
            }
            catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException)
            {
                LogFailed(logger, exception, reference);
            }
        }
    }

    public void Dispose() => _client.Dispose();

    [LoggerMessage(Level = LogLevel.Information, Message = "Mock callback for {Reference} was answered with {Status}")]
    private static partial void LogSent(ILogger logger, string reference, int status);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Mock callback for {Reference} did not arrive")]
    private static partial void LogFailed(ILogger logger, Exception exception, string reference);
}
