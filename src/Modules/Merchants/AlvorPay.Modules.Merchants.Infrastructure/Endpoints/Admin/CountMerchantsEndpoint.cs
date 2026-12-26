using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Merchants.Domain;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class CountMerchantsEndpoint(MerchantsDbContext context)
    : EndpointWithoutRequest<MerchantCountsResponse>
{
    public override void Configure()
    {
        Get("admin/dashboard/merchants");
        Permissions(PlatformPermissions.DashboardRead);
        Summary(summary => summary.Summary = "Count merchants by status");
    }

    public override async Task HandleAsync(CancellationToken ct) => await Send.OkAsync(
        new MerchantCountsResponse(
            await context.Merchants.CountAsync(merchant => merchant.Status == MerchantStatus.Active, ct),
            await context.Merchants.CountAsync(merchant => merchant.Status == MerchantStatus.Suspended, ct),
            await context.Merchants.CountAsync(merchant => merchant.Verification == VerificationStatus.Submitted, ct)),
        ct);
}
