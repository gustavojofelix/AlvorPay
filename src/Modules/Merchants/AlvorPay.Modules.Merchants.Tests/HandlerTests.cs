using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Application;
using AlvorPay.Modules.Merchants.Application.Applications;
using AlvorPay.Modules.Merchants.Application.Credentials;
using AlvorPay.Modules.Merchants.Application.Merchants;
using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Tests;

public sealed class HandlerTests
{
    private static readonly Actor Operator = new("admin-cli:tester", "test-computer");

    private readonly FakeMerchantStore _store = new();

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Registering_creates_an_active_merchant_and_an_audit_record()
    {
        Guid merchantId = await RegisterMerchantAsync("  FleetOpsMZ ");

        Merchant merchant = Assert.Single(_store.Merchants);
        Assert.Equal("FleetOpsMZ", merchant.Name);
        Assert.Equal(MerchantStatus.Active, merchant.Status);
        Modules.Audit.Contracts.AdministrativeActionPerformed audit = Assert.Single(_store.Audit);
        Assert.Equal("merchant.registered", audit.Action);
        Assert.Equal(merchantId, audit.ResourceId);
        Assert.Equal(merchantId, audit.MerchantId);
        Assert.Equal(Operator.Name, audit.Actor);
        Assert.Equal(Operator.Origin, audit.Origin);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task A_name_is_required(string? name)
    {
        Result<Guid> result = await new RegisterMerchantHandler(_store, TimeProvider.System)
            .HandleAsync(new RegisterMerchant(name!, Operator), Cancellation);

        Assert.Equal(ErrorType.Validation, result.Error.Type);
        Assert.Empty(_store.Merchants);
    }

    [Fact]
    public async Task A_name_that_is_too_long_is_refused()
    {
        Guid merchantId = await RegisterMerchantAsync();

        Result<Guid> result = await new RegisterApplicationHandler(_store, TimeProvider.System)
            .HandleAsync(new RegisterApplication(merchantId, new string('x', 201), Operator), Cancellation);

        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    [Fact]
    public async Task Payment_methods_are_off_until_enabled_and_each_change_is_audited_once()
    {
        Guid merchantId = await RegisterMerchantAsync();
        Merchant merchant = _store.Merchants[0];
        Assert.Empty(merchant.PaymentMethods);

        await ChangeMethodAsync(merchantId, "MPESA", true);
        await ChangeMethodAsync(merchantId, "MPESA", true);
        await ChangeMethodAsync(merchantId, "EMOLA", true);
        await ChangeMethodAsync(merchantId, "MPESA", false);
        Result unknown = await ChangeMethodAsync(merchantId, "CASH", true);
        Result nobody = await ChangeMethodAsync(Guid.NewGuid(), "MPESA", true);

        Assert.Equal(["EMOLA"], merchant.PaymentMethods);
        Assert.Equal(
            ["merchant.payment-method-enabled:MPESA", "merchant.payment-method-enabled:EMOLA",
             "merchant.payment-method-disabled:MPESA"],
            _store.Audit.Skip(1).Select(audit => audit.Action));
        Assert.Equal(MerchantErrors.UnknownPaymentMethod, unknown.Error);
        Assert.Equal(MerchantErrors.MerchantNotFound, nobody.Error);
    }

    private Task<Result> ChangeMethodAsync(Guid merchantId, string method, bool isEnabled) =>
        new ChangePaymentMethodHandler(_store, TimeProvider.System).HandleAsync(
            new ChangePaymentMethod(merchantId, method, isEnabled, Operator), Cancellation);

    [Fact]
    public async Task Suspending_twice_is_audited_once()
    {
        Guid merchantId = await RegisterMerchantAsync();
        ChangeMerchantStatusHandler handler = new(_store, TimeProvider.System);
        ChangeMerchantStatus request = new(merchantId, MerchantStatus.Suspended, Operator);

        Assert.True((await handler.HandleAsync(request, Cancellation)).IsSuccess);
        Assert.True((await handler.HandleAsync(request, Cancellation)).IsSuccess);

        Assert.Single(_store.Audit, audit => audit.Action == "merchant.suspended");
    }

    [Fact]
    public async Task A_suspended_or_unknown_merchant_cannot_add_applications()
    {
        Guid merchantId = await RegisterMerchantAsync();
        await new ChangeMerchantStatusHandler(_store, TimeProvider.System)
            .HandleAsync(new ChangeMerchantStatus(merchantId, MerchantStatus.Suspended, Operator), Cancellation);
        RegisterApplicationHandler handler = new(_store, TimeProvider.System);

        Result<Guid> suspended = await handler.HandleAsync(new(merchantId, "App", Operator), Cancellation);
        Result<Guid> unknown = await handler.HandleAsync(new(Guid.NewGuid(), "App", Operator), Cancellation);

        Assert.Equal(MerchantErrors.MerchantSuspended, suspended.Error);
        Assert.Equal(MerchantErrors.MerchantNotFound, unknown.Error);
    }

    [Fact]
    public async Task A_third_active_credential_is_refused_until_one_is_revoked()
    {
        Guid applicationId = await RegisterApplicationAsync();
        IssuedCredential first = (await IssueAsync(applicationId)).Value;
        Assert.True((await IssueAsync(applicationId)).IsSuccess);

        Result<IssuedCredential> third = await IssueAsync(applicationId);
        await RevokeAsync(applicationId, first.CredentialId);
        Result<IssuedCredential> replacement = await IssueAsync(applicationId);

        Assert.Equal(MerchantErrors.TooManyCredentials, third.Error);
        Assert.True(replacement.IsSuccess);
    }

    [Fact]
    public async Task Revoking_twice_is_audited_once_and_an_unknown_credential_is_reported()
    {
        Guid applicationId = await RegisterApplicationAsync();
        IssuedCredential issued = (await IssueAsync(applicationId)).Value;

        Assert.True((await RevokeAsync(applicationId, issued.CredentialId)).IsSuccess);
        Assert.True((await RevokeAsync(applicationId, issued.CredentialId)).IsSuccess);
        Result unknown = await RevokeAsync(applicationId, Guid.NewGuid());

        Assert.Single(_store.Audit, audit => audit.Action == "credential.revoked");
        Assert.Equal(MerchantErrors.CredentialNotFound, unknown.Error);
    }

    [Fact]
    public async Task A_key_is_not_returned_when_saving_fails()
    {
        Guid applicationId = await RegisterApplicationAsync();
        _store.SaveResult = Result.Failure(MerchantErrors.ConcurrentChange);

        Result<IssuedCredential> issued = await IssueAsync(applicationId);

        Assert.Equal(MerchantErrors.ConcurrentChange, issued.Error);
        Assert.DoesNotContain(_store.Audit, audit => audit.Action == "credential.issued");
    }

    private async Task<Guid> RegisterMerchantAsync(string name = "Merchant") =>
        (await new RegisterMerchantHandler(_store, TimeProvider.System)
            .HandleAsync(new RegisterMerchant(name, Operator), Cancellation)).Value;

    private async Task<Guid> RegisterApplicationAsync() =>
        (await new RegisterApplicationHandler(_store, TimeProvider.System).HandleAsync(
            new RegisterApplication(await RegisterMerchantAsync(), "App", Operator), Cancellation)).Value;

    private Task<Result<IssuedCredential>> IssueAsync(Guid applicationId) =>
        new IssueCredentialHandler(_store, TimeProvider.System).HandleAsync(
            new IssueCredential(applicationId, CredentialEnvironment.Sandbox, Operator), Cancellation);

    private Task<Result> RevokeAsync(Guid applicationId, Guid credentialId) =>
        new RevokeCredentialHandler(_store, TimeProvider.System).HandleAsync(
            new RevokeCredential(applicationId, credentialId, Operator), Cancellation);
}
