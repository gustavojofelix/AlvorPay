using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Domain;
using ApplicationEntity = AlvorPay.Modules.Merchants.Domain.Application;

namespace AlvorPay.Modules.Merchants.Application.Credentials;

public sealed class IssueCredentialHandler(IMerchantStore store, TimeProvider timeProvider)
{
    public async Task<Result<IssuedCredential>> HandleAsync(
        IssueCredential request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Scopes.Count == 0 || request.Scopes.Except(MerchantPermissions.ForApiKeys).Any())
        {
            return Result.Failure<IssuedCredential>(MerchantErrors.InvalidScopes);
        }

        ApplicationEntity? application =
            await store.FindApplicationAsync(request.ApplicationId, cancellationToken);
        if (application is null)
        {
            return Result.Failure<IssuedCredential>(MerchantErrors.ApplicationNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        ApiKey key = ApiKey.Generate(request.Environment);
        Result<ApiCredential> issued =
            application.IssueCredential(key.KeyId, key.HashSecret(), key.Environment, [.. request.Scopes.Distinct()], now);
        if (!issued.IsSuccess)
        {
            return Result.Failure<IssuedCredential>(issued.Error);
        }

        store.Outbox.Record(
            request.Actor, "credential.issued", "credential", issued.Value.Id, application.MerchantId, now);
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess
            ? Result.Success(new IssuedCredential(issued.Value.Id, key))
            : Result.Failure<IssuedCredential>(saved.Error);
    }
}
