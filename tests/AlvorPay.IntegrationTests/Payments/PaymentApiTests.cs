using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using AlvorPay.IntegrationTests.Platform;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Merchants.Domain;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.IntegrationTests.Payments;

public sealed class PaymentApiTests(Containers containers)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_payment_is_created_as_pending_and_can_be_read()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);

        using HttpResponseMessage created = await PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "key-1");
        string body = await created.Content.ReadAsStringAsync(Cancellation);
        JsonElement payment = JsonDocument.Parse(body).RootElement;
        JsonElement read = await tester.Client.GetFromJsonAsync<JsonElement>(created.Headers.Location, Cancellation);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("PENDING", payment.GetProperty("status").GetString());
        Assert.Equal(15000, payment.GetProperty("amount").GetInt64());
        Assert.Equal("MZN", payment.GetProperty("currency").GetString());
        Assert.Equal("MPESA", payment.GetProperty("method").GetString());
        Assert.Equal("*********000", payment.GetProperty("customerPhoneNumber").GetString());
        Assert.DoesNotContain("258841234000", body, StringComparison.Ordinal);
        Assert.Equal(payment.GetProperty("id").GetGuid(), read.GetProperty("id").GetGuid());
        Assert.Equal("ORDER-1", read.GetProperty("merchantReference").GetString());
        Assert.Equal(payment.GetProperty("createdAt").GetString(), read.GetProperty("createdAt").GetString());
    }

    /// <summary>Clients differ in whether they name a content type when they send nothing.</summary>
    [Theory]
    [InlineData(null)]
    [InlineData("application/json")]
    public async Task An_empty_body_is_fine_only_where_none_is_needed(string? contentType)
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreateAsync();

        (HttpStatusCode read, _) = await SendEmptyAsync(tester, HttpMethod.Get, $"payments/{id}", contentType);
        (HttpStatusCode cancelled, _) =
            await SendEmptyAsync(tester, HttpMethod.Post, $"payments/{id}/cancellation", contentType);
        (HttpStatusCode created, string problem) =
            await SendEmptyAsync(tester, HttpMethod.Post, "payments", contentType);

        Assert.Equal(HttpStatusCode.OK, read);
        Assert.True((int)cancelled is >= 200 and < 300, $"{cancelled}");
        Assert.Equal(HttpStatusCode.BadRequest, created);
        Assert.Contains("VALIDATION_FAILED", problem, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("amount", 0)]
    [InlineData("amount", -100)]
    [InlineData("currency", "USD")]
    [InlineData("currency", null)]
    [InlineData("method", "CASH")]
    [InlineData("method", "0")]
    [InlineData("merchantReference", "")]
    [InlineData("merchantReference", "<script>")]
    [InlineData("customerPhoneNumber", "841234567")]
    [InlineData("customerPhoneNumber", "258811234567")]
    [InlineData("amount", 150.5)]
    [InlineData("amount", "15000")]
    public async Task Invalid_input_is_refused_and_names_the_field(string field, object? value)
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Dictionary<string, object?> body = PaymentTester.Body();
        body[field] = value;

        using HttpResponseMessage response = await PaymentTester.PostAsync(tester.Client, body, "key-1");
        JsonElement problem = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("VALIDATION_FAILED", problem.GetProperty("code").GetString());
        Assert.Equal(32, problem.GetProperty("traceId").GetString()!.Length);
        Assert.Equal(field, Assert.Single(problem.GetProperty("errors").EnumerateObject()).Name);

        // The key was not used up, so the corrected request works.
        using HttpResponseMessage corrected = await PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "key-1");
        Assert.Equal(HttpStatusCode.Created, corrected.StatusCode);
    }

    [Fact]
    public async Task The_idempotency_key_is_required_and_read_only_from_the_header()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Dictionary<string, object?> body = PaymentTester.Body();
        body["idempotencyKey"] = "key-1";

        using HttpResponseMessage response = await PaymentTester.PostAsync(tester.Client, body, key: null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Idempotency-Key", await response.Content.ReadAsStringAsync(Cancellation), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_body_that_is_not_json_is_refused()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        using HttpRequestMessage request = new(HttpMethod.Post, "/api/v1/payments")
        {
            Content = new StringContent("{bad", Encoding.UTF8, "application/json"),
        };
        request.Headers.Add("Idempotency-Key", "key-1");

        using HttpResponseMessage response = await tester.Client.SendAsync(request, Cancellation);
        JsonElement problem = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("body", Assert.Single(problem.GetProperty("errors").EnumerateObject()).Name);
    }

    [Fact]
    public async Task The_api_description_shows_how_to_create_a_payment()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        using HttpClient client = PlatformHarness.CreateClient(
            tester.Harness.StartApi(("environment", "Development")), apiKey: null);

        JsonElement document = await client.GetFromJsonAsync<JsonElement>("/openapi/v1.json", Cancellation);
        JsonElement path = document.GetProperty("paths").GetProperty("/api/v1/payments");
        string reference = path.GetProperty("post").GetProperty("requestBody").GetProperty("content")
            .GetProperty("application/json").GetProperty("schema").GetProperty("$ref").GetString()!;
        JsonElement body = document.GetProperty("components").GetProperty("schemas")
            .GetProperty(reference.Split('/')[^1]).GetProperty("properties");

        Assert.Equal(
            PaymentTester.Body().Keys.Concat(
                ["description", "customerName", "customerEmail", "returnUrl", "cancelUrl", "metadata", "expiresInMinutes"])
                .Order(StringComparer.Ordinal),
            body.EnumerateObject().Select(property => property.Name).Order(StringComparer.Ordinal));
        Assert.Equal("Idempotency-Key", Assert.Single(
            path.GetProperty("post").GetProperty("parameters").EnumerateArray()).GetProperty("name").GetString());
        Assert.DoesNotContain(
            path.GetProperty("get").GetProperty("parameters").EnumerateArray(),
            parameter => parameter.TryGetProperty("required", out JsonElement required) && required.GetBoolean());
    }

    [Fact]
    public async Task Business_rules_have_their_own_codes()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Dictionary<string, object?> card = PaymentTester.Body();
        card["method"] = "VISA";

        await AssertProblemAsync(tester.Client, card, "key-1", HttpStatusCode.UnprocessableEntity, "PAYMENT_METHOD_NOT_AVAILABLE");
        using HttpResponseMessage first = await PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "key-2");
        await tester.Harness.RunAsync("suspend-merchant", tester.Merchant.Id.ToString());
        await AssertProblemAsync(tester.Client, PaymentTester.Body(), "key-3", HttpStatusCode.Forbidden, "MERCHANT_SUSPENDED");

        // A suspended merchant can still learn what happened to a payment it already made.
        using HttpResponseMessage replay = await PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "key-2");
        using HttpResponseMessage read = await tester.Client.GetAsync(first.Headers.Location, Cancellation);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
    }

    [Fact]
    public async Task A_method_works_only_while_it_is_enabled_for_the_merchant()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        TestMerchant newcomer = await tester.Harness.CreateMerchantAsync("Newcomer");
        using HttpClient newcomerClient = PlatformHarness.CreateClient(tester.Api, newcomer.Credential.Key);
        Guid existing = await tester.CreateAsync();

        // Another merchant's methods do not count.
        await AssertProblemAsync(
            newcomerClient, PaymentTester.Body(), "key-1", HttpStatusCode.UnprocessableEntity, "PAYMENT_METHOD_NOT_ENABLED");
        await tester.Harness.RunAsync("disable-payment-method", tester.Merchant.Id.ToString(), "MPESA");
        await AssertProblemAsync(
            tester.Client, PaymentTester.Body(), "key-1", HttpStatusCode.UnprocessableEntity, "PAYMENT_METHOD_NOT_ENABLED");
        await tester.ProcessAsync();
        JsonElement application =
            await tester.Client.GetFromJsonAsync<JsonElement>("/api/v1/applications/current", Cancellation);
        await tester.Harness.RunAsync("enable-payment-method", tester.Merchant.Id.ToString(), "MPESA");
        using HttpResponseMessage retried = await PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "key-1");

        Assert.Equal(PaymentStatus.Succeeded, (await tester.LoadAsync(existing)).Status);
        Assert.Equal("EMOLA", Assert.Single(application.GetProperty("merchant").GetProperty("paymentMethods")
            .EnumerateArray()).GetString());
        Assert.Equal(HttpStatusCode.Created, retried.StatusCode);
    }

    [Fact]
    public void Merchants_and_payments_know_the_same_methods() => Assert.Equal(
        Enum.GetNames<PaymentMethod>().Select(name => name.ToUpperInvariant()),
        PaymentMethods.All);

    [Fact]
    public async Task Repeating_a_request_returns_the_original_answer()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        using HttpResponseMessage first = await PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "key-1");
        await tester.ProcessAsync();

        using HttpResponseMessage second = await PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "key-1");
        Dictionary<string, object?> changed = PaymentTester.Body();
        changed["amount"] = 15001;

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal("true", Assert.Single(second.Headers.GetValues("Idempotency-Replayed")));
        Assert.False(first.Headers.Contains("Idempotency-Replayed"));
        Assert.Equal(first.Headers.Location, second.Headers.Location);
        Assert.Equal(
            await first.Content.ReadAsStringAsync(Cancellation), await second.Content.ReadAsStringAsync(Cancellation));
        await AssertProblemAsync(tester.Client, changed, "key-1", HttpStatusCode.UnprocessableEntity, "IDEMPOTENCY_KEY_REUSED");
        Assert.Equal(1, await CountPaymentsAsync(tester));
    }

    [Fact]
    public async Task Concurrent_requests_with_one_key_create_one_payment()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);

        HttpResponseMessage[] responses = await Task.WhenAll(Enumerable.Range(0, 20)
            .Select(_ => PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "key-1")));

        Assert.All(responses, response =>
            Assert.True(response.StatusCode is HttpStatusCode.Created or HttpStatusCode.Conflict, $"{response.StatusCode}"));
        Assert.Single(responses
            .Where(response => response.StatusCode == HttpStatusCode.Created)
            .Select(response => response.Headers.Location).Distinct());
        Assert.Equal(1, await CountPaymentsAsync(tester));
        Array.ForEach(responses, response => response.Dispose());
    }

    [Fact]
    public async Task A_key_in_use_by_a_running_request_gives_a_conflict()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        await using AsyncServiceScope scope = tester.Harness.CreateScope(tester.Merchant.Id);
        PaymentsDbContext context = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
        await using (await context.Database.BeginTransactionAsync(Cancellation))
        {
            string name = $"{tester.Merchant.ApplicationId}:payments.create:key-1";
            await context.Database.ExecuteSqlAsync(
                $"SELECT pg_advisory_xact_lock(hashtextextended({name}, 0))", Cancellation);
            await AssertProblemAsync(
                tester.Client, PaymentTester.Body(), "key-1", HttpStatusCode.Conflict, "IDEMPOTENCY_KEY_IN_PROGRESS");
        }

        using HttpResponseMessage retry = await PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "key-1");
        Assert.Equal(HttpStatusCode.Created, retry.StatusCode);
    }

    [Fact]
    public async Task Payments_are_visible_only_to_the_application_that_created_them()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        Guid id = await tester.CreateAsync();
        TestMerchant stranger = await tester.Harness.CreateMerchantAsync("Stranger");
        string sibling = await tester.Harness.RunAsync("register-application", tester.Merchant.Id.ToString(), "Sibling");
        TestCredential siblingKey = await tester.Harness.IssueAsync(sibling);

        foreach (string key in new[] { stranger.Credential.Key, siblingKey.Key })
        {
            using HttpClient client = PlatformHarness.CreateClient(tester.Api, key);
            using HttpResponseMessage read = await client.GetAsync($"/api/v1/payments/{id}", Cancellation);
            JsonElement page = await client.GetFromJsonAsync<JsonElement>("/api/v1/payments", Cancellation);

            Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
            Assert.Equal(0, page.GetProperty("items").GetArrayLength());
        }
    }

    [Fact]
    public async Task Another_application_can_use_the_same_key_for_its_own_payment()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        TestMerchant other = await tester.Harness.CreateMerchantAsync("Other");
        await tester.Harness.EnablePaymentMethodsAsync(other);
        using HttpClient otherClient = PlatformHarness.CreateClient(tester.Api, other.Credential.Key);

        using HttpResponseMessage first = await PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "key-1");
        using HttpResponseMessage second = await PaymentTester.PostAsync(otherClient, PaymentTester.Body(), "key-1");

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.NotEqual(first.Headers.Location, second.Headers.Location);
    }

    [Fact]
    public async Task Pages_cover_every_payment_once_from_newest_to_oldest()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        List<Guid> created = [];
        for (int i = 0; i < 5; i++)
        {
            created.Add(await tester.CreateAsync());
            await Task.Delay(2, Cancellation);
        }

        List<Guid> listed = [];
        string? cursor = null;
        do
        {
            JsonElement page = await tester.Client.GetFromJsonAsync<JsonElement>(
                $"/api/v1/payments?limit=2&merchantReference=ORDER-1{(cursor is null ? "" : $"&cursor={cursor}")}",
                Cancellation);
            listed.AddRange(page.GetProperty("items").EnumerateArray().Select(item => item.GetProperty("id").GetGuid()));
            cursor = page.GetProperty("nextCursor").GetString();
        }
        while (cursor is not null);

        created.Reverse();
        Assert.Equal(created, listed);
        using HttpResponseMessage tooMany = await tester.Client.GetAsync("/api/v1/payments?limit=101", Cancellation);
        Assert.Equal(HttpStatusCode.BadRequest, tooMany.StatusCode);
    }

    private static async Task AssertProblemAsync(
        HttpClient client,
        object body,
        string key,
        HttpStatusCode status,
        string code)
    {
        using HttpResponseMessage response = await PaymentTester.PostAsync(client, body, key);
        JsonElement problem = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, problem.GetProperty("code").GetString());
        Assert.Equal(32, problem.GetProperty("traceId").GetString()!.Length);
    }

    private static async Task<int> CountPaymentsAsync(PaymentTester tester)
    {
        await using AsyncServiceScope scope = tester.Harness.CreateScope(platform: true);
        return await scope.ServiceProvider.GetRequiredService<PaymentsDbContext>().Payments.CountAsync(Cancellation);
    }

    private static async Task<(HttpStatusCode Status, string Body)> SendEmptyAsync(
        PaymentTester tester,
        HttpMethod method,
        string path,
        string? contentType)
    {
        using HttpRequestMessage request = new(method, $"/api/v1/{path}");
        request.Headers.Add("Idempotency-Key", "empty");
        if (contentType is not null)
        {
            request.Content = new ByteArrayContent([]);
            request.Content.Headers.ContentType = new(contentType);
        }

        using HttpResponseMessage response = await tester.Client.SendAsync(request, Cancellation);
        return (response.StatusCode, await response.Content.ReadAsStringAsync(Cancellation));
    }
}
