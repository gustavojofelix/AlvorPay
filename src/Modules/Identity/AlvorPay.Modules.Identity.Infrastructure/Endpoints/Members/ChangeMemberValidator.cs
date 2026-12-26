using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Domain;
using FastEndpoints;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Members;

public sealed class ChangeMemberValidator : Validator<ChangeMemberRequest>
{
    public ChangeMemberValidator() => RuleFor(request => request.Role).MustBe<ChangeMemberRequest, MerchantRole>();
}
