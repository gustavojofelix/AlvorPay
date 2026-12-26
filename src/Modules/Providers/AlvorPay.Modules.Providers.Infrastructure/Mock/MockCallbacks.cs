using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Providers.Infrastructure.Mock;

/// <summary>Writes and reads the mock's signed callbacks.</summary>
public static class MockCallbacks
{
    public const string TimestampHeader = "Mock-Timestamp";
    public const string SignatureHeader = "Mock-Signature";

    /// <summary>An older message may be a recording that someone sends again.</summary>
    private static readonly TimeSpan MaxAge = TimeSpan.FromMinutes(5);

    public static (string Timestamp, string Signature, byte[] Body) Write(
        string secret,
        string eventId,
        string reference,
        ProviderResult result,
        DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(result);
        byte[] body = JsonSerializer.SerializeToUtf8Bytes(
            new MockCallbackBody(
                eventId,
                reference,
                result.Outcome.ToString(),
                result.ProviderReference,
                result.CollectedAmount?.MinorUnits,
                result.CollectedAmount?.Currency.Code,
                result.FailureReason),
            JsonSerializerOptions.Web);
        string timestamp = now.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        return (timestamp, Sign(secret, timestamp, body), body);
    }

    /// <returns>Null unless the signature is right and the message is recent and complete.</returns>
    public static VerifiedCallback? Read(string secret, ProviderCallback callback, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(callback);
        if (string.IsNullOrEmpty(secret)
            || !callback.Headers.TryGetValue(TimestampHeader, out string? timestamp)
            || !callback.Headers.TryGetValue(SignatureHeader, out string? signature)
            || !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(Sign(secret, timestamp, callback.Body.Span)), Encoding.UTF8.GetBytes(signature))
            || !long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out long seconds)
            || Math.Abs(now.ToUnixTimeSeconds() - seconds) > MaxAge.TotalSeconds)
        {
            return null;
        }

        MockCallbackBody? body;
        try
        {
            body = JsonSerializer.Deserialize<MockCallbackBody>(callback.Body.Span, JsonSerializerOptions.Web);
        }
        catch (JsonException)
        {
            return null;
        }

        if (body is not { EventId.Length: > 0 and <= 100, Reference.Length: > 0 }
            || !Enum.TryParse(body.Outcome, out ProviderOutcome outcome))
        {
            return null;
        }

        Money? amount = body.Amount is { } minorUnits && Currency.TryFromCode(body.Currency, out Currency? currency)
            ? new Money(minorUnits, currency!)
            : null;
        return new VerifiedCallback(
            body.EventId,
            body.Reference,
            new ProviderResult(outcome, body.ProviderReference, amount, body.FailureReason));
    }

    private static string Sign(string secret, string timestamp, ReadOnlySpan<byte> body)
    {
        byte[] content = [.. Encoding.UTF8.GetBytes($"{timestamp}."), .. body];
        return Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), content));
    }
}
