using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Billing.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class CreatePlanValidator : Validator<CreatePlanRequest>
{
    public CreatePlanValidator()
    {
        RuleFor(request => request.Code).NotEmpty().MaximumLength(Plan.MaxCodeLength);
        RuleFor(request => request.Name).NotEmpty().MaximumLength(Plan.MaxNameLength);
        RuleFor(request => request.Description).MaximumLength(Plan.MaxDescriptionLength);
        RuleFor(request => request.Interval).MustBe<CreatePlanRequest, BillingInterval>();
        RuleFor(request => request.PriceMinorUnits).NotNull().InclusiveBetween(0, Plan.MaxAmount);
        RuleFor(request => request.TaxMinorUnits).NotNull().InclusiveBetween(0, Plan.MaxAmount);
    }
}
