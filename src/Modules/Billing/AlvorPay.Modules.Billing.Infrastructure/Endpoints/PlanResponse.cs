using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Billing.Domain;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints;

/// <param name="Interval"><c>MONTHLY</c> or <c>YEARLY</c>.</param>
/// <param name="PriceMinorUnits">Of one period, without tax.</param>
/// <param name="TaxMinorUnits">Of one period.</param>
/// <param name="IsRetired">No new subscription can use it.</param>
public sealed record PlanResponse(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    string Interval,
    long PriceMinorUnits,
    long TaxMinorUnits,
    string Currency,
    bool IsRetired,
    DateTimeOffset CreatedAt)
{
    public static PlanResponse From(Plan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return new PlanResponse(
            plan.Id,
            plan.Code,
            plan.Name,
            plan.Description,
            plan.Interval.ToText(),
            plan.PriceMinorUnits,
            plan.TaxMinorUnits,
            plan.CurrencyCode,
            plan.RetiredAt is not null,
            plan.CreatedAt);
    }
}
