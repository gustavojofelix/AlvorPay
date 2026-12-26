using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class GetMerchantEndpoint(MerchantsDbContext context) : Endpoint<MerchantRequest, MerchantResponse>
{
    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}");
        Permissions(MerchantPermissions.MerchantRead);
        Summary(summary => summary.Summary = "Get a merchant");
    }

    public override async Task HandleAsync(MerchantRequest req, CancellationToken ct) => await Send.OkAsync(
        MerchantResponse.From(await context.Merchants.AsNoTracking().SingleAsync(row => row.Id == req.MerchantId, ct)),
        ct);
}
