using AlvorPay.Modules.Merchants.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Merchants.Infrastructure.Persistence;

internal sealed class MerchantPaymentMethods(MerchantsDbContext context) : IMerchantPaymentMethods
{
    public Task<bool> IsEnabledAsync(Guid merchantId, string method, CancellationToken cancellationToken) =>
        context.Merchants.AnyAsync(
            merchant => merchant.Id == merchantId && merchant.PaymentMethods.Contains(method), cancellationToken);
}
