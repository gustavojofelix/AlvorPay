using AlvorPay.Modules.Billing.Domain;

namespace AlvorPay.Modules.Billing.Application;

/// <param name="PriceMinorUnits">Without tax.</param>
/// <param name="TaxMinorUnits">An amount, not a rate.</param>
public sealed record NewPlan(
    string Code,
    string Name,
    string? Description,
    BillingInterval Interval,
    long PriceMinorUnits,
    long TaxMinorUnits);
