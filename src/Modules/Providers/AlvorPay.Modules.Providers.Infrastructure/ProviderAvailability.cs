using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Providers.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Providers.Infrastructure;

internal sealed class ProviderAvailability(ProvidersDbContext context) : IProviderAvailability
{
    public async Task<bool> IsAvailableAsync(string providerCode, CancellationToken cancellationToken) =>
        !await context.Settings.AnyAsync(
            setting => setting.Code == providerCode && !setting.IsEnabled, cancellationToken);
}
