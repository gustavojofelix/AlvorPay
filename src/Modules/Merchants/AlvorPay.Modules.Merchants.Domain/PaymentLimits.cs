namespace AlvorPay.Modules.Merchants.Domain;

/// <summary>Limits in minor units, set by Alvor staff. Null means no limit of that kind.</summary>
/// <param name="MinAmount">The smallest single payment.</param>
/// <param name="MaxAmount">The largest single payment.</param>
/// <param name="DailyAmount">The most that can be collected in one day in Mozambique.</param>
public sealed record PaymentLimits(long? MinAmount = null, long? MaxAmount = null, long? DailyAmount = null)
{
    public bool IsValid =>
        MinAmount is null or > 0
        && MaxAmount is null or > 0
        && DailyAmount is null or > 0
        && !(MinAmount > MaxAmount)
        && !(MaxAmount > DailyAmount)
        && !(MinAmount > DailyAmount);
}
