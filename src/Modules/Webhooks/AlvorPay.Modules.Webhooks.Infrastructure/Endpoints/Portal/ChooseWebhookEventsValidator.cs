using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class ChooseWebhookEventsValidator : Validator<ChooseWebhookEventsRequest>
{
    public ChooseWebhookEventsValidator() =>
        RuleFor(request => request.Events).Cascade(CascadeMode.Stop).NotEmpty().MustBeEvents();
}
