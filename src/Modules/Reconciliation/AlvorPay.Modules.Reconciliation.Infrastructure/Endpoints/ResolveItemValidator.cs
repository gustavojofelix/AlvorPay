using AlvorPay.Modules.Reconciliation.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class ResolveItemValidator : Validator<ResolveItemRequest>
{
    public ResolveItemValidator() =>
        RuleFor(request => request.Resolution).NotEmpty().MaximumLength(ReconciliationItem.MaxResolutionLength);
}
