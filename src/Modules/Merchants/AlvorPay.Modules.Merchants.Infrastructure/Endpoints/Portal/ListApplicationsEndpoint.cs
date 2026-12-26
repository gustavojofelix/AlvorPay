using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class ListApplicationsEndpoint(MerchantsDbContext context)
    : Endpoint<MerchantRequest, IReadOnlyList<ApplicationResponse>>
{
    // Far more than anyone needs. A limit still keeps one request from reading without end.
    private const int MaxApplications = 200;

    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/applications");
        Permissions(MerchantPermissions.ApplicationsRead);
        Summary(summary => summary.Summary = "List the applications of a merchant");
    }

    public override async Task HandleAsync(MerchantRequest req, CancellationToken ct) =>
        await Send.OkAsync(await context.ListAsync(req.MerchantId, cursor: null, MaxApplications, ct), ct);
}
