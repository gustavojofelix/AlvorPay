using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Credentials;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class CreateKeyEndpoint(IssueCredentialHandler handler, IOptions<ApiCredentialOptions> options)
    : Endpoint<CreateKeyRequest, CreatedKeyResponse>
{
    public override void Configure()
    {
        Post("portal/merchants/{merchantId:guid}/applications/{applicationId:guid}/keys");
        Permissions(MerchantPermissions.CredentialsWrite);
        Summary(summary =>
        {
            summary.Summary = "Create an API key";
            summary.Description =
                "The key is shown once. An application can have two active keys, so that a new one can replace "
                + "the old one without downtime: create, deploy, then revoke.";
        });
    }

    public override async Task HandleAsync(CreateKeyRequest req, CancellationToken ct)
    {
        IssueCredential request = new(req.ApplicationId, options.Value.Environment!.Value, HttpContext.GetActor());
        Result<IssuedCredential> result =
            await handler.HandleAsync(req.Scopes is null ? request : request with { Scopes = req.Scopes }, ct);
        HttpContext.Response.Headers.CacheControl = "no-store";
        await Send.ResultAsync(result.IsSuccess
            ? TypedResults.Ok(new CreatedKeyResponse(result.Value.CredentialId, result.Value.Key.Reveal()))
            : result.Error.ToHttpResult());
    }
}
