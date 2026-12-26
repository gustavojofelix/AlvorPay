using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

internal static class MonitoredPayments
{
    /// <summary>Adds the names of the merchants, read once for all payments.</summary>
    public static async Task<IReadOnlyDictionary<Guid, MonitoredPayment>> DescribeAsync(
        this IMerchantDirectory merchants,
        IReadOnlyCollection<Payment> payments,
        CancellationToken cancellationToken)
    {
        IReadOnlyDictionary<Guid, MerchantSummary> names = await merchants.FindAsync(
            [.. payments.Select(payment => payment.MerchantId).Distinct()], cancellationToken);
        return payments.ToDictionary(
            payment => payment.Id,
            payment => new MonitoredPayment(
                PaymentView.From(payment),
                payment.MerchantId,
                names.TryGetValue(payment.MerchantId, out MerchantSummary? merchant)
                    ? merchant.Name
                    : payment.MerchantId.ToString()));
    }
}
