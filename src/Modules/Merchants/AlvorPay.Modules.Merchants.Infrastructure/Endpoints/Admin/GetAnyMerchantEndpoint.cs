using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Domain;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class GetAnyMerchantEndpoint(MerchantsDbContext context) : Endpoint<MerchantRequest, MerchantResponse>
{
    public override void Configure()
    {
        Get("admin/merchants/{merchantId:guid}");
        Permissions(PlatformPermissions.MerchantsRead);
        Summary(summary => summary.Summary = "Get any merchant");
    }

    public override async Task HandleAsync(MerchantRequest req, CancellationToken ct)
    {
        Merchant? merchant =
            await context.Merchants.AsNoTracking().SingleOrDefaultAsync(row => row.Id == req.MerchantId, ct);
        await Send.ResultAsync(merchant is null
            ? MerchantErrors.MerchantNotFound.ToHttpResult()
            : TypedResults.Ok(MerchantResponse.From(merchant)));
    }
}
