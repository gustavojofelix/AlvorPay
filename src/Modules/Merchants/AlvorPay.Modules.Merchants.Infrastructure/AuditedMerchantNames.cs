using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Contracts;

namespace AlvorPay.Modules.Merchants.Infrastructure;

internal sealed class AuditedMerchantNames(IMerchantDirectory directory) : IMerchantNames
{
    public async Task<IReadOnlyDictionary<Guid, string>> FindNamesAsync(
        IReadOnlyCollection<Guid> merchantIds,
        CancellationToken cancellationToken) =>
        (await directory.FindAsync(merchantIds, cancellationToken))
            .ToDictionary(pair => pair.Key, pair => pair.Value.Name);
}
