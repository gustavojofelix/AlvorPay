using System.Text;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Providers.Infrastructure.Mock;

namespace AlvorPay.ProviderContractTests;

public sealed class MockCallbackTests
{
    private const string Secret = "secret";

    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void A_signed_message_says_exactly_what_was_sent()
    {
        ProviderResult sent = new(ProviderOutcome.Succeeded, "MOCK-1", new Money(15000, Currency.Mzn));

        VerifiedCallback? read = MockCallbacks.Read(Secret, Write(sent), Now);

        Assert.Equal(new VerifiedCallback("event-1", "reference-1", sent), read);
    }

    [Theory]
    [InlineData("changed body")]
    [InlineData("other secret")]
    [InlineData("no secret")]
    [InlineData("too old")]
    [InlineData("from the future")]
    [InlineData("no signature")]
    [InlineData("other time")]
    public void Anything_else_is_not_believed(string defect)
    {
        ProviderCallback callback = Write(new ProviderResult(ProviderOutcome.Succeeded));
        Dictionary<string, string> headers = new(callback.Headers);
        string body = Encoding.UTF8.GetString(callback.Body.Span);
        string secret = Secret;
        DateTimeOffset now = Now;
        switch (defect)
        {
            case "changed body":
                body = body.Replace("reference-1", "reference-2", StringComparison.Ordinal);
                break;
            case "other secret":
                secret = "other";
                break;
            case "no secret":
                secret = string.Empty;
                break;
            case "too old":
                now = Now.AddMinutes(6);
                break;
            case "from the future":
                now = Now.AddMinutes(-6);
                break;
            case "no signature":
                headers.Remove(MockCallbacks.SignatureHeader);
                break;
            default:
                headers[MockCallbacks.TimestampHeader] = Now.AddMinutes(1).ToUnixTimeSeconds().ToString();
                break;
        }

        Assert.Null(MockCallbacks.Read(secret, new ProviderCallback(headers, Encoding.UTF8.GetBytes(body)), now));
    }

    private static ProviderCallback Write(ProviderResult result)
    {
        (string timestamp, string signature, byte[] body) =
            MockCallbacks.Write(Secret, "event-1", "reference-1", result, Now);
        return new ProviderCallback(
            new Dictionary<string, string>
            {
                [MockCallbacks.TimestampHeader] = timestamp,
                [MockCallbacks.SignatureHeader] = signature,
            },
            body);
    }
}
