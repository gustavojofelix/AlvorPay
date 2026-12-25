import { CodeExamples } from '../../article';

function get(path: string): CodeExamples {
  return {
    curl: `curl "$ALVORPAY_URL${path}" \\
  -H "Authorization: Bearer $ALVORPAY_KEY"`,
    node: `const response = await fetch(process.env.ALVORPAY_URL + '${path}', {
  headers: { Authorization: 'Bearer ' + process.env.ALVORPAY_KEY },
});
console.log(response.status, await response.json());`,
    csharp: `using System.Net.Http.Headers;

using HttpClient client = new()
{
    BaseAddress = new Uri(Environment.GetEnvironmentVariable("ALVORPAY_URL")!),
};
client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
    "Bearer", Environment.GetEnvironmentVariable("ALVORPAY_KEY"));

using HttpResponseMessage response = await client.GetAsync("${path}");
Console.WriteLine($"{(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}");`,
  };
}

export const CURRENT_APPLICATION = get('/api/v1/applications/current');
export const READ_PAYMENT = get('/api/v1/payments/0197f3a1-2b8f-7c11-8d42-6e9a1f4c5d30');
export const LIST_PAYMENTS = get('/api/v1/payments?merchantReference=ORDER-1042&limit=20');
