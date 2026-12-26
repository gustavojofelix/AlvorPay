using System.Linq.Expressions;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Contracts;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Payments.Infrastructure.Reports;

internal sealed class MoneyRecords(PaymentsDbContext context) : IMoneyRecords
{
    public Task<IReadOnlyList<MoneyRecord>> ListSucceededAsync(
        string providerCode,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken) =>
        ReadAsync(
            payment => payment.ProviderCode == providerCode
                && payment.Transitions.Any(change => change.ToStatus == PaymentStatus.Succeeded
                    && change.OccurredAt >= from && change.OccurredAt < to),
            refund => refund.ProviderCode == providerCode
                && refund.Transitions.Any(change => change.ToStatus == RefundStatus.Succeeded
                    && change.OccurredAt >= from && change.OccurredAt < to),
            cancellationToken);

    public async Task<IReadOnlyList<MoneyRecord>> FindAsync(
        string providerCode,
        IReadOnlyCollection<string> references,
        CancellationToken cancellationToken)
    {
        List<MoneyRecord> found = [];
        foreach (string[] chunk in references.Distinct().Chunk(1000))
        {
            found.AddRange(await ReadAsync(
                payment => payment.ProviderCode == providerCode
                    && payment.Attempts.Any(attempt => chunk.Contains(attempt.Reference)),
                refund => refund.ProviderCode == providerCode && chunk.Contains(refund.Reference),
                cancellationToken));
        }

        return found;
    }

    private async Task<IReadOnlyList<MoneyRecord>> ReadAsync(
        Expression<Func<Payment, bool>> payments,
        Expression<Func<Refund, bool>> refunds,
        CancellationToken cancellationToken)
    {
        List<Payment> collected = await context.Payments.AsNoTracking()
            .Include(payment => payment.Attempts).Where(payments).ToListAsync(cancellationToken);
        List<Refund> refunded = await context.Refunds.AsNoTracking().Where(refunds).ToListAsync(cancellationToken);
        return
        [
            .. collected.SelectMany(payment => payment.Attempts.Select(attempt => new MoneyRecord(
                attempt.Reference,
                payment.Id,
                null,
                payment.MerchantId,
                payment.ProviderReference,
                payment.Amount,
                payment.Status.ToText(),
                payment.Status == PaymentStatus.Succeeded))),
            .. refunded.Select(refund => new MoneyRecord(
                refund.Reference,
                refund.PaymentId,
                refund.Id,
                refund.MerchantId,
                refund.ProviderReference,
                refund.Amount,
                refund.Status.ToText(),
                refund.Status == RefundStatus.Succeeded)),
        ];
    }
}
