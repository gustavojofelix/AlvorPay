namespace AlvorPay.Modules.Audit.Contracts;

/// <summary>
/// Names for the audit log. Merchants implements it, because every module may depend on Audit and Audit may
/// depend on none.
/// </summary>
public interface IMerchantNames
{
    /// <returns>The names of the merchants that exist, by ID.</returns>
    Task<IReadOnlyDictionary<Guid, string>> FindNamesAsync(
        IReadOnlyCollection<Guid> merchantIds,
        CancellationToken cancellationToken);
}
