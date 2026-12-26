using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Applications;
using AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class RegisterApplicationEndpoint(RegisterApplicationHandler handler)
    : Endpoint<CreateApplicationRequest, CreatedResponse>
{
    public override void Configure()
    {
        Post("admin/merchants/{merchantId:guid}/applications");
        Permissions(PlatformPermissions.MerchantsWrite);
        Summary(summary => summary.Summary = "Create an application for any merchant");
    }

    public override async Task HandleAsync(CreateApplicationRequest req, CancellationToken ct)
    {
        Result<Guid> result = await handler.HandleAsync(
            new RegisterApplication(req.MerchantId, req.Name ?? string.Empty, HttpContext.GetActor()), ct);
        await Send.ResultAsync(result.IsSuccess
            ? TypedResults.Ok(new CreatedResponse(result.Value))
            : result.Error.ToHttpResult());
    }
}
