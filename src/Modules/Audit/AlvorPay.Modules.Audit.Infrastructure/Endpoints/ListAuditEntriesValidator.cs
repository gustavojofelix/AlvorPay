using AlvorPay.BuildingBlocks.Infrastructure.Http;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Audit.Infrastructure.Endpoints;

public sealed class ListAuditEntriesValidator : Validator<ListAuditEntriesRequest>
{
    public ListAuditEntriesValidator()
    {
        this.ValidatePage();
        RuleFor(request => request.Action).MaximumLength(200);
        RuleFor(request => request.Actor).MaximumLength(200);
        RuleFor(request => request.ResourceType).MaximumLength(200);
    }
}
