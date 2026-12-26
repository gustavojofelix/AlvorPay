using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Reconciliation.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class ListBatchesValidator : Validator<ListBatchesRequest>
{
    public ListBatchesValidator()
    {
        this.ValidatePage();
        RuleFor(request => request.Status).MustBe<ListBatchesRequest, BatchStatus>()
            .When(request => request.Status is not null);
    }
}
