using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Applications;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class CreateApplicationEndpoint(RegisterApplicationHandler handler)
    : Endpoint<CreateApplicationRequest, CreatedResponse>
{
    public override void Configure()
    {
        Post("portal/merchants/{merchantId:guid}/applications");
        Permissions(MerchantPermissions.ApplicationsWrite);
        Summary(summary => summary.Summary = "Create an application");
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
