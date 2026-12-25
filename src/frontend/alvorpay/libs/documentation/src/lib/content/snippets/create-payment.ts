import { CodeExamples } from '../../article';

// The address and the key are always variables. No example holds anything that looks like a real key.

export const CREATE_PAYMENT: CodeExamples = {
  curl: `curl "$ALVORPAY_URL/api/v1/payments" \\
  -H "Authorization: Bearer $ALVORPAY_KEY" \\
  -H "Content-Type: application/json" \\
  -H "Idempotency-Key: order-1042-payment-1" \\
  -d '{
    "merchantReference": "ORDER-1042",
    "amount": 15000,
    "currency": "MZN",
    "method": "MPESA",
    "customerPhoneNumber": "258841234000"
  }'`,
  node: `const response = await fetch(process.env.ALVORPAY_URL + '/api/v1/payments', {
  method: 'POST',
  headers: {
    Authorization: 'Bearer ' + process.env.ALVORPAY_KEY,
    'Content-Type': 'application/json',
    'Idempotency-Key': 'order-1042-payment-1',
  },
  body: JSON.stringify({
    merchantReference: 'ORDER-1042',
    amount: 15000,
    currency: 'MZN',
    method: 'MPESA',
    customerPhoneNumber: '258841234000',
  }),
});
const answer = await response.json();
if (!response.ok) {
  throw new Error(answer.code + ', trace ' + answer.traceId);
}
console.log(answer.id, answer.status);`,
  csharp: `using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

using HttpClient client = new()
{
    BaseAddress = new Uri(Environment.GetEnvironmentVariable("ALVORPAY_URL")!),
};
client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
    "Bearer", Environment.GetEnvironmentVariable("ALVORPAY_KEY"));

using HttpRequestMessage request = new(HttpMethod.Post, "/api/v1/payments")
{
    Content = JsonContent.Create(new Dictionary<string, object>
    {
        ["merchantReference"] = "ORDER-1042",
        ["amount"] = 15000,
        ["currency"] = "MZN",
        ["method"] = "MPESA",
        ["customerPhoneNumber"] = "258841234000",
    }),
};
request.Headers.Add("Idempotency-Key", "order-1042-payment-1");

using HttpResponseMessage response = await client.SendAsync(request);
JsonElement answer = await response.Content.ReadFromJsonAsync<JsonElement>();
if (!response.IsSuccessStatusCode)
{
    throw new InvalidOperationException(answer.GetProperty("code").GetString());
}

Console.WriteLine($"{answer.GetProperty("id")} {answer.GetProperty("status")}");`,
};
