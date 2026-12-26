using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Credentials;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class RevokeKeyEndpoint(RevokeCredentialHandler handler) : Endpoint<KeyRequest>
{
    public override void Configure()
    {
        Delete("portal/merchants/{merchantId:guid}/applications/{applicationId:guid}/keys/{keyId:guid}");
        Permissions(MerchantPermissions.CredentialsWrite);
        Summary(summary => summary.Summary = "Revoke an API key at once");
    }

    public override async Task HandleAsync(KeyRequest req, CancellationToken ct) => await Send.ResultAsync(
        (await handler.HandleAsync(new RevokeCredential(req.ApplicationId, req.KeyId, HttpContext.GetActor()), ct))
        .ToHttpResult());
}
