using System.Buffers.Binary;
using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;

namespace AlvorPay.IntegrationTests.Identity;

/// <summary>A person with a browser and an authenticator app.</summary>
public sealed class PortalUser(HttpClient client, BrowserHandler browser, string email) : IDisposable
{
    public const string Password = "correct horse battery";

    private string? _authenticatorKey;
    private long _lastStep;

    public HttpClient Client { get; } = client;

    public BrowserHandler Browser { get; } = browser;

    public string Email { get; } = email;

    public IReadOnlyList<string> RecoveryCodes { get; private set; } = [];

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public Task<HttpResponseMessage> PostAsync(string path, object? body = null) =>
        Client.PostAsJsonAsync($"/api/v1/{path}", body ?? new { }, Cancellation);

    public Task<HttpResponseMessage> PutAsync(string path, object body) =>
        Client.PutAsJsonAsync($"/api/v1/{path}", body, Cancellation);

    public Task<HttpResponseMessage> DeleteAsync(string path) => Client.DeleteAsync($"/api/v1/{path}", Cancellation);

    public Task<HttpResponseMessage> TryGetAsync(string path) => Client.GetAsync($"/api/v1/{path}", Cancellation);

    public async Task<JsonElement> GetAsync(string path) => await ReadAsync(await TryGetAsync(path));

    public Task<HttpResponseMessage> EnterPasswordAsync(string password = Password) =>
        PostAsync("auth/sign-in", new { Email, password });

    /// <summary>Signs in completely, and sets up the authenticator app the first time.</summary>
    public async Task SignInAsync(string password = Password)
    {
        JsonElement started = await ReadAsync(await EnterPasswordAsync(password));
        if (started.GetProperty("nextStep").GetString() == "SET_UP_AUTHENTICATOR")
        {
            JsonElement setup = await ReadAsync(await PostAsync("auth/second-factor/setup"));
            _authenticatorKey = setup.GetProperty("key").GetString();
            _lastStep = 0;
        }

        JsonElement finished = await ReadAsync(await PostAsync("auth/second-factor", new { Code = NextCode() }));
        Assert.Equal("COMPLETE", finished.GetProperty("nextStep").GetString());
        if (finished.GetProperty("recoveryCodes").GetArrayLength() > 0)
        {
            RecoveryCodes = [.. finished.GetProperty("recoveryCodes").EnumerateArray().Select(code => code.GetString()!)];
        }
    }

    public static async Task<JsonElement> ReadAsync(HttpResponseMessage response)
    {
        string body = await response.Content.ReadAsStringAsync(Cancellation);
        Assert.True(response.IsSuccessStatusCode, $"{(int)response.StatusCode} {body}");
        response.Dispose();
        return body.Length == 0 ? default : JsonSerializer.Deserialize<JsonElement>(body);
    }

    public static async Task AssertRefusedAsync(HttpStatusCode status, string code, HttpResponseMessage response)
    {
        string body = await response.Content.ReadAsStringAsync(Cancellation);
        Assert.True(status == response.StatusCode, $"{(int)response.StatusCode} {body}");
        Assert.Equal(code, JsonSerializer.Deserialize<JsonElement>(body).GetProperty("code").GetString());
        response.Dispose();
    }

    public void Dispose() => Client.Dispose();

    /// <summary>
    /// A code that was not used yet. The API accepts the one before and the one after the current. Looking two
    /// seconds ahead keeps a code from expiring between here and the API.
    /// </summary>
    public string NextCode()
    {
        long current = (DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 2) / 30;
        _lastStep = Math.Max(_lastStep + 1, current - 1);
        Span<byte> counter = stackalloc byte[8];
        BinaryPrimitives.WriteInt64BigEndian(counter, _lastStep);
#pragma warning disable CA5350 // The standard for authenticator apps.
        byte[] hash = HMACSHA1.HashData(FromBase32(_authenticatorKey!), counter);
#pragma warning restore CA5350
        int number = BinaryPrimitives.ReadInt32BigEndian(hash.AsSpan(hash[^1] & 15)) & int.MaxValue;
        return (number % 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
    }

    private static byte[] FromBase32(string text)
    {
        string bits = string.Concat(text.Select(letter => Convert.ToString(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567".IndexOf(letter, StringComparison.Ordinal), 2).PadLeft(5, '0')));
        return [.. Enumerable.Range(0, bits.Length / 8).Select(index => Convert.ToByte(bits.Substring(index * 8, 8), 2))];
    }
}
