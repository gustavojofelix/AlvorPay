using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Domain;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ListMerchantsEndpoint(MerchantsDbContext context)
    : Endpoint<ListMerchantsRequest, CursorPage<MerchantResponse>>
{
    public override void Configure()
    {
        Get("admin/merchants");
        Permissions(PlatformPermissions.MerchantsRead);
        Summary(summary => summary.Summary = "List merchants, newest first");
    }

    public override async Task HandleAsync(ListMerchantsRequest req, CancellationToken ct)
    {
        IQueryable<Merchant> query = context.Merchants.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(req.Name))
        {
            // EF Core escapes % and _, so they are ordinary characters here.
            string part = req.Name.Trim().ToUpperInvariant();
#pragma warning disable CA1862, CA1304, CA1311 // The database compares, and it knows no .NET cultures.
            query = query.Where(merchant => merchant.Name.ToUpper().Contains(part));
#pragma warning restore CA1862, CA1304, CA1311
        }

        if (EnumText.Parse<MerchantStatus>(req.Status) is { } status)
        {
            query = query.Where(merchant => merchant.Status == status);
        }

        if (EnumText.Parse<VerificationStatus>(req.Verification) is { } verification)
        {
            query = query.Where(merchant => merchant.Verification == verification);
        }

        if (req.Cursor is { } cursor)
        {
            query = query.Where(merchant => merchant.Id < cursor);
        }

        int limit = req.GetPageSize();
        List<Merchant> rows = await query.OrderByDescending(merchant => merchant.Id).Take(limit + 1).ToListAsync(ct);
        await Send.OkAsync(rows.ToPage(limit, MerchantResponse.From, merchant => merchant.Id), ct);
    }
}
