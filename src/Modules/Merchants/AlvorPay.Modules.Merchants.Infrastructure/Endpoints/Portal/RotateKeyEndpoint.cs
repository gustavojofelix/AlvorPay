using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Credentials;
using AlvorPay.Modules.Merchants.Domain;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class RotateKeyEndpoint(IssueCredentialHandler handler, MerchantsDbContext context)
    : Endpoint<KeyRequest, CreatedKeyResponse>
{
    public override void Configure()
    {
        Post("portal/merchants/{merchantId:guid}/applications/{applicationId:guid}/keys/{keyId:guid}/rotate");
        Permissions(MerchantPermissions.CredentialsWrite);
        Summary(summary =>
        {
            summary.Summary = "Create a key that replaces another one";
            summary.Description = "The new key has the same scopes. The old one works until you revoke it.";
        });
    }

    public override async Task HandleAsync(KeyRequest req, CancellationToken ct)
    {
        ApiCredential? old = await context.Credentials.AsNoTracking().SingleOrDefaultAsync(
            key => key.Id == req.KeyId && key.ApplicationId == req.ApplicationId && key.RevokedAt == null, ct);
        if (old is null)
        {
            await Send.ResultAsync(MerchantErrors.CredentialNotFound.ToHttpResult());
            return;
        }

        Result<IssuedCredential> result = await handler.HandleAsync(
            new IssueCredential(req.ApplicationId, old.Environment, HttpContext.GetActor()) { Scopes = old.Scopes },
            ct);
        HttpContext.Response.Headers.CacheControl = "no-store";
        await Send.ResultAsync(result.IsSuccess
            ? TypedResults.Ok(new CreatedKeyResponse(result.Value.CredentialId, result.Value.Key.Reveal()))
            : result.Error.ToHttpResult());
    }
}
