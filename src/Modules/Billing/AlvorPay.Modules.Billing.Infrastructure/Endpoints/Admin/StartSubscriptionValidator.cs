using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class StartSubscriptionValidator : Validator<StartSubscriptionRequest>
{
    public StartSubscriptionValidator()
    {
        RuleFor(request => request.MerchantId).NotEmpty();
        RuleFor(request => request.PlanId).NotEmpty();
        RuleFor(request => request.StartsOn).NotNull().LessThan(new DateOnly(2200, 1, 1));
    }
}
