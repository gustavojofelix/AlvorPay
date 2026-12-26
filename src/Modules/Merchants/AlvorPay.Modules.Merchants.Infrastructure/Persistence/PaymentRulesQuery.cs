using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Merchants.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AlvorPay.Modules.Merchants.Infrastructure.Persistence;

internal sealed class PaymentRulesQuery(MerchantsDbContext context, IOptions<ApiCredentialOptions> options)
    : IPaymentRules
{
    public async Task<PaymentRules?> FindAsync(Guid applicationId, CancellationToken cancellationToken)
    {
        var found = await context.Applications.AsNoTracking()
            .Where(application => application.Id == applicationId)
            .Join(
                context.Merchants.AsNoTracking(),
                application => application.MerchantId,
                merchant => merchant.Id,
                (application, merchant) => new { Application = application, Merchant = merchant })
            .SingleOrDefaultAsync(cancellationToken);
        if (found is null)
        {
            return null;
        }

        // Without the setting it is safer to assume that real money moves.
        bool isSandbox = options.Value.Environment == CredentialEnvironment.Sandbox;
        return new PaymentRules(
            found.Merchant.Status == MerchantStatus.Suspended || !found.Application.IsActive,
            !isSandbox && found.Merchant.Verification != VerificationStatus.Verified,
            found.Application.PaymentMethods.Count == 0
                ? found.Merchant.PaymentMethods
                : [.. found.Merchant.PaymentMethods.Intersect(found.Application.PaymentMethods)],
            found.Merchant.Limits.MinAmount,
            found.Merchant.Limits.MaxAmount,
            found.Merchant.Limits.DailyAmount);
    }
}
