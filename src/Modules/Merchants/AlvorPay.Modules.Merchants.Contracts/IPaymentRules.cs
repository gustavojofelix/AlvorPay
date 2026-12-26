namespace AlvorPay.Modules.Merchants.Contracts;

public interface IPaymentRules
{
    /// <returns>What applies to new payments now, or null when the application is not visible to the caller.</returns>
    Task<PaymentRules?> FindAsync(Guid applicationId, CancellationToken cancellationToken);
}
