namespace AlvorPay.Modules.Merchants.Contracts;

public interface IApplicationDirectory
{
    /// <returns>The merchant that owns the application, or null when it is not visible to the caller.</returns>
    Task<Guid?> FindMerchantIdAsync(Guid applicationId, CancellationToken cancellationToken);
}
