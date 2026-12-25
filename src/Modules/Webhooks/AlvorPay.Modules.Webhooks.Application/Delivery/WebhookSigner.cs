using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace AlvorPay.Modules.Webhooks.Application.Delivery;

public static class WebhookSigner
{
    /// <summary>
    /// Signs <c>{timestamp}.{body}</c> with HMAC-SHA256, using the whole text of each secret as the key.
    /// </summary>
    /// <returns>One <c>v1=</c> value for each secret, separated by commas.</returns>
    public static string Sign(IEnumerable<string> secrets, long timestamp, string body)
    {
        byte[] content = Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"{timestamp}.{body}"));
        return string.Join(',', secrets.Select(secret =>
            "v1=" + Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), content))));
    }
}
