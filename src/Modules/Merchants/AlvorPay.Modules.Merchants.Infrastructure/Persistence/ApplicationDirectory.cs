using AlvorPay.Modules.Merchants.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Merchants.Infrastructure.Persistence;

internal sealed class ApplicationDirectory(MerchantsDbContext context) : IApplicationDirectory
{
    public Task<Guid?> FindMerchantIdAsync(Guid applicationId, CancellationToken cancellationToken) =>
        context.Applications
            .Where(application => application.Id == applicationId)
            .Select(application => (Guid?)application.MerchantId)
            .SingleOrDefaultAsync(cancellationToken);
}
