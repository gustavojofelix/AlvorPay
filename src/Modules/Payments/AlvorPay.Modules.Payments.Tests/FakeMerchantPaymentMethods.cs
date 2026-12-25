using AlvorPay.Modules.Merchants.Contracts;

namespace AlvorPay.Modules.Payments.Tests;

internal sealed class FakeMerchantPaymentMethods : IMerchantPaymentMethods
{
    public bool IsEnabled { get; set; } = true;

    public Task<bool> IsEnabledAsync(Guid merchantId, string method, CancellationToken cancellationToken) =>
        Task.FromResult(IsEnabled);
}
