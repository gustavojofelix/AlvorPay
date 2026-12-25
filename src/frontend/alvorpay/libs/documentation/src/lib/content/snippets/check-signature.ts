import { CodeExamples } from '../../article';

export const CHECK_SIGNATURE: CodeExamples = {
  node: `import { createHmac, timingSafeEqual } from 'node:crypto';

// rawBody is the body as received, before parsing it.
export function isFromAlvorPay(rawBody, timestamp, signatures, secret, now = Date.now() / 1000) {
  if (!(Math.abs(now - Number(timestamp)) <= 300)) {
    return false;
  }
  const hash = createHmac('sha256', secret).update(timestamp + '.').update(rawBody).digest('hex');
  const expected = Buffer.from('v1=' + hash);
  return signatures.split(',').some((signature) => {
    const received = Buffer.from(signature.trim());
    return received.length === expected.length && timingSafeEqual(received, expected);
  });
}`,
  csharp: `using System.Globalization;
using System.Security.Cryptography;
using System.Text;

public static class AlvorPayWebhook
{
    // rawBody is the body as received, before parsing it.
    public static bool IsAuthentic(
        byte[] rawBody, string timestamp, string signatures, string secret, DateTimeOffset now)
    {
        if (!long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out long sentAt)
            || Math.Abs(now.ToUnixTimeSeconds() - sentAt) > 300)
        {
            return false;
        }

        byte[] signed = [.. Encoding.UTF8.GetBytes(timestamp + "."), .. rawBody];
        byte[] hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), signed);
        byte[] expected = Encoding.ASCII.GetBytes("v1=" + Convert.ToHexStringLower(hash));
        return signatures.Split(',').Any(signature => CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(signature.Trim()), expected));
    }
}`,
};
