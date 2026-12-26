extern alias api;

using System.Net.Http.Json;
using System.Text.Json;
using AlvorPay.IntegrationTests.Platform;
using AlvorPay.IntegrationTests.Support;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Infrastructure.Processing;
using AlvorPay.Modules.Providers.Infrastructure.Mock;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.IntegrationTests.Payments;

/// <summary>A merchant that creates payments over HTTP, with a worker that moves only when a test says so.</summary>
public sealed class PaymentTester : IAsyncDisposable
{
    private PaymentTester(PlatformHarness harness, TestMerchant merchant)
    {
        Harness = harness;
        Merchant = merchant;
        Api = harness.StartApi();
        Client = PlatformHarness.CreateClient(Api, merchant.Credential.Key);
    }

    public PlatformHarness Harness { get; }

    public TestMerchant Merchant { get; }

    public WebApplicationFactory<api::Program> Api { get; }

    public HttpClient Client { get; }

    public PaymentProcessor Processor => Harness.Services.GetRequiredService<PaymentProcessor>();

    /// <summary>The provider that <see cref="Processor"/> calls.</summary>
    public MockPaymentProvider Provider => Harness.Services.GetRequiredService<MockPaymentProvider>();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public static async Task<PaymentTester> StartAsync(Containers containers)
    {
        PlatformHarness harness = await PlatformHarness.StartAsync(containers);
        TestMerchant merchant = await harness.CreateMerchantAsync("Merchant");
        await harness.EnablePaymentMethodsAsync(merchant);
        return new PaymentTester(harness, merchant);
    }

    public static Dictionary<string, object?> Body(MockScenario scenario = MockScenario.Success) => new()
    {
        ["merchantReference"] = "ORDER-1",
        ["amount"] = 15000,
        ["currency"] = "MZN",
        ["method"] = "MPESA",
        ["customerPhoneNumber"] = $"258841234{(int)scenario:000}",
    };

    public static Task<HttpResponseMessage> PostAsync(HttpClient client, object body, string? key) =>
        PostAsync(client, "payments", body, key);

    public static async Task<HttpResponseMessage> PostAsync(HttpClient client, string path, object body, string? key)
    {
        using HttpRequestMessage request = new(HttpMethod.Post, $"/api/v1/{path}")
        {
            Content = JsonContent.Create(body),
        };
        if (key is not null)
        {
            request.Headers.Add("Idempotency-Key", key);
        }

        return await client.SendAsync(request, Cancellation);
    }

    public async Task<Guid> CreateAsync(MockScenario scenario = MockScenario.Success)
    {
        using HttpResponseMessage response = await PostAsync(Client, Body(scenario), Guid.NewGuid().ToString());
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation)).GetProperty("id").GetGuid();
    }

    /// <summary>Runs the worker until nothing is due.</summary>
    public async Task ProcessAsync()
    {
        while (await Processor.ProcessNextAsync(Cancellation))
        {
        }
    }

    /// <summary>Creates a payment and collects it.</summary>
    public async Task<Guid> CreatePaidAsync()
    {
        Guid id = await CreateAsync();
        await ProcessAsync();
        return id;
    }

    /// <summary>Runs the worker for refunds until nothing is due.</summary>
    public async Task ProcessRefundsAsync()
    {
        while (await Harness.Services.GetRequiredService<RefundProcessor>().ProcessNextAsync(Cancellation))
        {
        }
    }

    /// <summary>Moves the clock past the next check and runs the worker.</summary>
    public Task ProcessLaterAsync()
    {
        Harness.Time.Advance(TimeSpan.FromHours(2));
        return ProcessAsync();
    }

    public async Task<Payment> LoadAsync(Guid id)
    {
        await using AsyncServiceScope scope = Harness.CreateScope(Merchant.Id);
        return await scope.ServiceProvider.GetRequiredService<PaymentsDbContext>().Payments
            .AsNoTracking().AsSplitQuery()
            .Include(payment => payment.Attempts)
            .Include(payment => payment.Transitions)
            .Include(payment => payment.Reviews)
            .SingleAsync(payment => payment.Id == id, Cancellation);
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await Harness.DisposeAsync();
    }
}
