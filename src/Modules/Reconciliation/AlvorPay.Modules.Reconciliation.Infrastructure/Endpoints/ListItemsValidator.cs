using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Reconciliation.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class ListItemsValidator : Validator<ListItemsRequest>
{
    public ListItemsValidator()
    {
        this.ValidatePage();
        RuleFor(request => request.Finding).MustBe<ListItemsRequest, MatchResult>()
            .When(request => request.Finding is not null);
    }
}
