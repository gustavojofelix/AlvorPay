using System.Net;
using System.Text.Json;
using AlvorPay.IntegrationTests.Identity;
using AlvorPay.IntegrationTests.Payments;
using AlvorPay.IntegrationTests.Support;

namespace AlvorPay.IntegrationTests.Platform;

/// <summary>What merchants manage themselves, and what Alvor staff decide about them.</summary>
public sealed class MerchantPortalTests(Containers containers)
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_merchant_is_verified_only_after_it_gave_its_details_and_staff_checked_them()
    {
        await using PortalTester tester = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await tester.Harness.CreateMerchantAsync("Shop");
        PortalUser owner = await tester.AddMemberAsync(merchant, "owner@shop.test", "OWNER");
        PortalUser staff = await tester.AddStaffAsync("staff@alvor.test", "ADMINISTRATOR");
        string own = $"portal/merchants/{merchant.Id}";
        string admin = $"admin/merchants/{merchant.Id}";

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.UnprocessableEntity,
            "PROFILE_INCOMPLETE",
            await owner.PostAsync($"{own}/verification-requests"));
        await PortalUser.ReadAsync(await owner.PutAsync(own, Profile("400123456")));
        await PortalUser.ReadAsync(await owner.PostAsync($"{own}/verification-requests"));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.UnprocessableEntity,
            "VERIFIED_DETAILS_LOCKED",
            await owner.PutAsync(own, Profile("400999999")));
        JsonElement waiting = await staff.GetAsync("admin/merchants?verification=SUBMITTED");
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.BadRequest,
            "INVALID_NOTE",
            await staff.PutAsync($"{admin}/verification", new { isAccepted = false }));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.BadRequest,
            "VALIDATION_FAILED",
            await staff.PutAsync($"{admin}/verification", new { note = "Neither yes nor no." }));
        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.BadRequest,
            "VALIDATION_FAILED",
            await staff.PutAsync($"{admin}/payment-methods/MPESA", new { }));
        await PortalUser.ReadAsync(await staff.PutAsync(
            $"{admin}/verification", new { isAccepted = false, note = "The address is not complete." }));
        JsonElement rejected = await owner.GetAsync(own);
        await PortalUser.ReadAsync(await owner.PostAsync($"{own}/verification-requests"));
        await PortalUser.ReadAsync(await staff.PutAsync($"{admin}/verification", new { isAccepted = true }));

        Assert.Equal(1, waiting.GetProperty("items").GetArrayLength());
        Assert.Equal("REJECTED", rejected.GetProperty("verification").GetString());
        Assert.Equal("The address is not complete.", rejected.GetProperty("verificationNote").GetString());
        Assert.Equal("VERIFIED", (await owner.GetAsync(own)).GetProperty("verification").GetString());
    }

    [Fact]
    public async Task Staff_limits_apply_to_the_next_payment()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        PortalUser staff = await PortalTester.On(tester.Harness, tester.Api)
            .AddStaffAsync("staff@alvor.test", "ADMINISTRATOR");
        string limits = $"admin/merchants/{tester.Merchant.Id}/limits";

        await PortalUser.AssertRefusedAsync(
            HttpStatusCode.BadRequest,
            "INVALID_LIMITS",
            await staff.PutAsync(limits, new { minAmount = 500, maxAmount = 100 }));
        await PortalUser.ReadAsync(await staff.PutAsync(limits, new { maxAmount = 15000, dailyAmount = 20000 }));
        using HttpResponseMessage first = await PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "a");
        using HttpResponseMessage second = await PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "b");
        Dictionary<string, object?> large = PaymentTester.Body();
        large["amount"] = 15001;
        using HttpResponseMessage third = await PaymentTester.PostAsync(tester.Client, large, "c");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, third.StatusCode);
    }

    [Fact]
    public async Task A_key_is_created_with_scopes_used_rotated_and_revoked()
    {
        await using PortalTester tester = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await tester.Harness.CreateMerchantAsync("Shop");
        PortalUser developer = await tester.AddMemberAsync(merchant, "dev@shop.test", "DEVELOPER");
        string application = $"portal/merchants/{merchant.Id}/applications/{merchant.ApplicationId}";
        using HttpResponseMessage revokedFirst =
            await developer.DeleteAsync($"{application}/keys/{merchant.Credential.Id}");

        using HttpResponseMessage unknownScope =
            await developer.PostAsync($"{application}/keys", new { scopes = new[] { "members:write" } });
        JsonElement key = await PortalUser.ReadAsync(
            await developer.PostAsync($"{application}/keys", new { scopes = new[] { "payments:read" } }));
        string keyId = key.GetProperty("id").GetString()!;
        HttpStatusCode read = await CallAsync(tester, key, HttpMethod.Get);
        HttpStatusCode write = await CallAsync(tester, key, HttpMethod.Post);
        JsonElement rotated = await PortalUser.ReadAsync(await developer.PostAsync($"{application}/keys/{keyId}/rotate"));
        HttpStatusCode oldKey = await CallAsync(tester, key, HttpMethod.Get);
        using HttpResponseMessage revoked = await developer.DeleteAsync($"{application}/keys/{keyId}");
        HttpStatusCode revokedKey = await CallAsync(tester, key, HttpMethod.Get);
        HttpStatusCode newKeyWrites = await CallAsync(tester, rotated, HttpMethod.Post);
        JsonElement listed = await developer.GetAsync($"{application}/keys");

        Assert.Equal(HttpStatusCode.NoContent, revokedFirst.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, unknownScope.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read);
        Assert.Equal(HttpStatusCode.Forbidden, write);
        Assert.Equal(HttpStatusCode.OK, oldKey);
        Assert.Equal(HttpStatusCode.NoContent, revoked.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, revokedKey);
        Assert.Equal(HttpStatusCode.Forbidden, newKeyWrites);
        Assert.Contains(listed.EnumerateArray(), row => row.GetProperty("id").GetString() == keyId
            && row.GetProperty("lastUsedAt").ValueKind == JsonValueKind.String);
        Assert.DoesNotContain(key.GetProperty("key").GetString()!, listed.GetRawText(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_disabled_application_loses_access_until_it_is_turned_on_again()
    {
        await using PaymentTester tester = await PaymentTester.StartAsync(containers);
        PortalUser developer = await PortalTester.On(tester.Harness, tester.Api)
            .AddMemberAsync(tester.Merchant, "dev@shop.test", "DEVELOPER");
        string application = $"portal/merchants/{tester.Merchant.Id}/applications/{tester.Merchant.ApplicationId}";

        await PortalUser.ReadAsync(await developer.PutAsync($"{application}/status", new { status = "DISABLED" }));
        using HttpResponseMessage disabled = await tester.Client.GetAsync("/api/v1/payments", Cancellation);
        await PortalUser.ReadAsync(await developer.PutAsync($"{application}/status", new { status = "ACTIVE" }));
        await PortalUser.ReadAsync(await developer.PutAsync(
            application, new { name = "Till", description = "In the shop", paymentMethods = new[] { "EMOLA" } }));
        using HttpResponseMessage otherMethod =
            await PaymentTester.PostAsync(tester.Client, PaymentTester.Body(), "key-1");

        Assert.Equal(HttpStatusCode.Unauthorized, disabled.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, otherMethod.StatusCode);
    }

    [Fact]
    public async Task Nobody_reaches_another_merchant_or_more_than_their_role_allows()
    {
        await using PortalTester tester = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await tester.Harness.CreateMerchantAsync("Shop");
        TestMerchant other = await tester.Harness.CreateMerchantAsync("Other");
        PortalUser viewer = await tester.AddMemberAsync(merchant, "viewer@shop.test", "VIEWER");
        PortalUser developer = await tester.AddMemberAsync(merchant, "dev@shop.test", "DEVELOPER");
        string own = $"portal/merchants/{merchant.Id}/applications";

        (HttpStatusCode Expected, HttpResponseMessage Response)[] attempts =
        [
            (HttpStatusCode.NotFound, await developer.TryGetAsync($"portal/merchants/{other.Id}")),
            (HttpStatusCode.NotFound, await developer.TryGetAsync($"portal/merchants/{other.Id}/applications")),
            (HttpStatusCode.NotFound, await developer.PostAsync($"{own}/{other.ApplicationId}/keys")),
            (HttpStatusCode.NotFound, await developer.PutAsync($"{own}/{other.ApplicationId}", new { name = "Mine" })),
            (HttpStatusCode.Forbidden, await viewer.PostAsync($"{own}/{merchant.ApplicationId}/keys")),
            (HttpStatusCode.Forbidden, await viewer.PostAsync(own, new { name = "New" })),
            (HttpStatusCode.Forbidden, await developer.TryGetAsync("admin/merchants")),
        ];

        Assert.All(attempts, attempt =>
        {
            Assert.Equal(attempt.Expected, attempt.Response.StatusCode);
            attempt.Response.Dispose();
        });
        Assert.Empty((await developer.GetAsync($"{own}/{other.ApplicationId}/keys")).EnumerateArray());
    }

    [Fact]
    public async Task Staff_and_the_merchant_see_who_changed_what_and_only_staff_see_the_address()
    {
        await using PortalTester tester = await PortalTester.StartAsync(containers);
        TestMerchant merchant = await tester.Harness.CreateMerchantAsync("Shop");
        TestMerchant other = await tester.Harness.CreateMerchantAsync("Other");
        PortalUser owner = await tester.AddMemberAsync(merchant, "owner@shop.test", "OWNER");
        PortalUser staff = await tester.AddStaffAsync("staff@alvor.test", "ADMINISTRATOR");
        await PortalUser.ReadAsync(await owner.PutAsync($"portal/merchants/{merchant.Id}", Profile("400123456")));
        await tester.Harness.StartWorkerAsync();
        string own = $"portal/merchants/{merchant.Id}/audit-entries";

        JsonElement entry = await WaitForAsync(staff, $"admin/audit-entries?merchantId={merchant.Id}");
        JsonElement seenByOwner = await WaitForAsync(owner, own);
        JsonElement attempted = await owner.GetAsync($"{own}?merchantId={other.Id}");

        Assert.Equal("Shop", entry.GetProperty("merchant").GetProperty("name").GetString());
        Assert.StartsWith("user:", entry.GetProperty("actor").GetString(), StringComparison.Ordinal);
        Assert.Equal(32, entry.GetProperty("correlationId").GetString()!.Length);
        Assert.Equal(JsonValueKind.Null, seenByOwner.GetProperty("ipAddress").ValueKind);
        Assert.DoesNotContain("400123456", entry.GetRawText(), StringComparison.Ordinal);
        Assert.DoesNotContain(other.Id.ToString(), attempted.GetRawText(), StringComparison.Ordinal);
    }

    private static object Profile(string taxNumber) => new
    {
        name = "Shop",
        legalName = "Shop, Lda",
        taxNumber,
        address = "Avenida 1, Maputo",
        website = "https://shop.co.mz",
        contactName = "Ana",
        contactEmail = "ana@shop.co.mz",
        contactPhone = "258841234567",
    };

    private static async Task<HttpStatusCode> CallAsync(PortalTester tester, JsonElement key, HttpMethod method)
    {
        using HttpClient client = PlatformHarness.CreateClient(tester.Api, key.GetProperty("key").GetString());
        using HttpResponseMessage response = method == HttpMethod.Get
            ? await client.GetAsync("/api/v1/payments", Cancellation)
            : await PaymentTester.PostAsync(client, PaymentTester.Body(), "key-1");
        return response.StatusCode;
    }

    /// <summary>The worker copies entries from the outbox, which takes a moment.</summary>
    private static async Task<JsonElement> WaitForAsync(PortalUser user, string path)
    {
        for (int attempt = 0; attempt < 150; attempt++)
        {
            foreach (JsonElement entry in (await user.GetAsync(path)).GetProperty("items").EnumerateArray())
            {
                if (entry.GetProperty("action").GetString() == "merchant.details-changed")
                {
                    return entry;
                }
            }

            await Task.Delay(200, Cancellation);
        }

        throw new TimeoutException("The audit entry did not arrive.");
    }
}
