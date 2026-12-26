using AlvorPay.BuildingBlocks.Infrastructure.Http;
using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

public sealed class ListReviewsValidator : Validator<ListReviewsRequest>
{
    public ListReviewsValidator() => this.ValidatePage();
}
