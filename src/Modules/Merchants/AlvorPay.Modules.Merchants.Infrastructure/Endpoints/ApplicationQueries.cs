using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints;

internal static class ApplicationQueries
{
    /// <summary>Applications that the current scope may see, newest first.</summary>
    public static async Task<List<ApplicationResponse>> ListAsync(
        this MerchantsDbContext context,
        Guid? merchantId,
        Guid? cursor,
        int count,
        CancellationToken cancellationToken)
    {
        var rows = await context.Applications.AsNoTracking()
            .Where(application => merchantId == null || application.MerchantId == merchantId)
            .Where(application => cursor == null || application.Id < cursor)
            .OrderByDescending(application => application.Id)
            .Take(count)
            .Join(
                context.Merchants,
                application => application.MerchantId,
                merchant => merchant.Id,
                (application, merchant) => new
                {
                    Application = application,
                    MerchantName = merchant.Name,
                    ActiveKeys = application.Credentials.Count(credential => credential.RevokedAt == null),
                })
            .ToListAsync(cancellationToken);
        return
        [
            .. rows.OrderByDescending(row => row.Application.Id).Select(row => new ApplicationResponse(
                row.Application.Id,
                new ApplicationMerchantResponse(row.Application.MerchantId, row.MerchantName),
                row.Application.Name,
                row.Application.Description,
                row.Application.IsActive ? "ACTIVE" : "DISABLED",
                row.Application.PaymentMethods,
                row.ActiveKeys,
                row.Application.CreatedAt)),
        ];
    }
}
