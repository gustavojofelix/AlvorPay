namespace AlvorPay.Modules.Merchants.Contracts;

/// <summary>Names of merchants, for lists that cover several of them. Check access before you use it.</summary>
public interface IMerchantDirectory
{
    /// <returns>The merchants that exist, by ID.</returns>
    Task<IReadOnlyDictionary<Guid, MerchantSummary>> FindAsync(
        IReadOnlyCollection<Guid> merchantIds,
        CancellationToken cancellationToken);
}
