namespace AlvorPay.Modules.Identity.Contracts;

public interface IMerchantAccess
{
    /// <returns>Null when the user does not belong to the merchant.</returns>
    Task<MerchantMembership?> FindAsync(Guid userId, Guid merchantId, CancellationToken cancellationToken);

    /// <summary>The merchants that a user belongs to.</summary>
    Task<IReadOnlyList<MerchantMembership>> ListMerchantsAsync(Guid userId, CancellationToken cancellationToken);
}
