using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ListAllApplicationsEndpoint(MerchantsDbContext context)
    : Endpoint<ListAllApplicationsRequest, CursorPage<ApplicationResponse>>
{
    public override void Configure()
    {
        Get("admin/applications");
        Permissions(PlatformPermissions.MerchantsRead);
        Summary(summary => summary.Summary = "List applications of every merchant, newest first");
    }

    public override async Task HandleAsync(ListAllApplicationsRequest req, CancellationToken ct)
    {
        int limit = req.GetPageSize();
        List<ApplicationResponse> rows = await context.ListAsync(req.MerchantId, req.Cursor, limit + 1, ct);
        await Send.OkAsync(rows.ToPage(limit, row => row, row => row.Id), ct);
    }
}
