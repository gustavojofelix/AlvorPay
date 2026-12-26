using AlvorPay.Modules.Merchants.Contracts;

namespace AlvorPay.Modules.Payments.Tests;

internal sealed class FakePaymentRules : IPaymentRules
{
    public PaymentRules? Rules { get; set; } = new(
        IsSuspended: false, NeedsVerification: false, ["MPESA"], MinAmount: null, MaxAmount: null, DailyAmount: null);

    public Task<PaymentRules?> FindAsync(Guid applicationId, CancellationToken cancellationToken) =>
        Task.FromResult(Rules);
}
