using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ListMerchantsValidator : Validator<ListMerchantsRequest>
{
    public ListMerchantsValidator()
    {
        this.ValidatePage();
        RuleFor(request => request.Name).MaximumLength(Merchant.MaxNameLength);
        RuleFor(request => request.Status).MustBe<ListMerchantsRequest, MerchantStatus>()
            .When(request => request.Status is not null);
        RuleFor(request => request.Verification).MustBe<ListMerchantsRequest, VerificationStatus>()
            .When(request => request.Verification is not null);
    }
}
