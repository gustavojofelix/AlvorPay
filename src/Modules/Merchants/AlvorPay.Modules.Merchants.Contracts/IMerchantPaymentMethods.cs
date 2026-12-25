namespace AlvorPay.Modules.Merchants.Contracts;

public interface IMerchantPaymentMethods
{
    /// <param name="merchantId">The merchant that wants to collect a payment.</param>
    /// <param name="method">A payment method such as <c>MPESA</c>.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>False unless Alvor staff have enabled the method for this merchant.</returns>
    Task<bool> IsEnabledAsync(Guid merchantId, string method, CancellationToken cancellationToken);
}
