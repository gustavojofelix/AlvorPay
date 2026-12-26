using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Members;

public sealed class InviteMemberValidator : Validator<InviteMemberRequest>
{
    public InviteMemberValidator() => RuleFor(request => request.Role).MustBe<InviteMemberRequest, MerchantRole>();
}
