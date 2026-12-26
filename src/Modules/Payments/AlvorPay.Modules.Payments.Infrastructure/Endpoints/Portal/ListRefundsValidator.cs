using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class ListRefundsValidator : Validator<ListRefundsRequest>
{
    public ListRefundsValidator()
    {
        this.ValidatePage();
        RuleFor(request => request.Status).MustBe<ListRefundsRequest, RefundStatus>()
            .When(request => request.Status is not null);
    }
}
