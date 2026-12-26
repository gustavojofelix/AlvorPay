using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Webhooks.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints;

public sealed class ListDeliveriesValidator : Validator<ListDeliveriesRequest>
{
    public ListDeliveriesValidator()
    {
        this.ValidatePage();
        RuleFor(request => request.Status).MustBe<ListDeliveriesRequest, DeliveryStatus>()
            .When(request => request.Status is not null);
        RuleFor(request => request.EventType).Must(type => WebhookEventTypes.All.Contains(type!))
            .WithMessage($"Must be one of {string.Join(", ", WebhookEventTypes.All)}.")
            .When(request => request.EventType is not null);
    }
}
