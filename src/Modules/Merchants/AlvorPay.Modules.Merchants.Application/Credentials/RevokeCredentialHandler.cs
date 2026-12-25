using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Domain;
using ApplicationEntity = AlvorPay.Modules.Merchants.Domain.Application;

namespace AlvorPay.Modules.Merchants.Application.Credentials;

public sealed class RevokeCredentialHandler(IMerchantStore store, TimeProvider timeProvider)
{
    /// <summary>Revokes a credential from the next request on. Repeating it succeeds without effect.</summary>
    public async Task<Result> HandleAsync(RevokeCredential request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ApplicationEntity? application =
            await store.FindApplicationAsync(request.ApplicationId, cancellationToken);
        if (application is null)
        {
            return Result.Failure(MerchantErrors.ApplicationNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Result<bool> revoked = application.RevokeCredential(request.CredentialId, now);
        if (!revoked.IsSuccess || !revoked.Value)
        {
            return revoked;
        }

        store.Outbox.Record(
            request.Actor, "credential.revoked", "credential", request.CredentialId, application.MerchantId, now);
        return await store.SaveAsync(cancellationToken);
    }
}
