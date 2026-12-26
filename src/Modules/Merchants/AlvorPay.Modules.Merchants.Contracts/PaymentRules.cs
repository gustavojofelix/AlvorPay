namespace AlvorPay.Modules.Merchants.Contracts;

/// <summary>What Alvor staff and the merchant allow for new payments. Amounts are in minor units.</summary>
/// <param name="IsSuspended">The merchant or the application is turned off.</param>
/// <param name="NeedsVerification">Real money moves here, and Alvor has not verified the merchant.</param>
/// <param name="Methods">The methods that the application may use, such as <c>MPESA</c>.</param>
/// <param name="MinAmount">The smallest payment, if there is a limit.</param>
/// <param name="MaxAmount">The largest payment, if there is a limit.</param>
/// <param name="DailyAmount">The most that the merchant may collect in one day, if there is a limit.</param>
public sealed record PaymentRules(
    bool IsSuspended,
    bool NeedsVerification,
    IReadOnlyList<string> Methods,
    long? MinAmount,
    long? MaxAmount,
    long? DailyAmount);
