using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Merchants;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class RegisterMerchantEndpoint(RegisterMerchantHandler handler)
    : Endpoint<RegisterMerchantRequest, CreatedResponse>
{
    public override void Configure()
    {
        Post("admin/merchants");
        Permissions(PlatformPermissions.MerchantsWrite);
        Summary(summary => summary.Summary = "Register a merchant");
    }

    public override async Task HandleAsync(RegisterMerchantRequest req, CancellationToken ct)
    {
        Result<Guid> result = await handler.HandleAsync(
            new RegisterMerchant(req.Name ?? string.Empty, HttpContext.GetActor()), ct);
        await Send.ResultAsync(result.IsSuccess
            ? TypedResults.Ok(new CreatedResponse(result.Value))
            : result.Error.ToHttpResult());
    }
}
