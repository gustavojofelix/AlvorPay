using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Domain;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ChangeMerchantStatusValidator : Validator<ChangeMerchantStatusRequest>
{
    public ChangeMerchantStatusValidator() =>
        RuleFor(request => request.Status).MustBe<ChangeMerchantStatusRequest, MerchantStatus>();
}
