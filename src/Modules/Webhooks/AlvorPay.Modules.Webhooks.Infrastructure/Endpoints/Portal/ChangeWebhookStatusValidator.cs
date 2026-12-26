using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class ChangeWebhookStatusValidator : Validator<ChangeWebhookStatusRequest>
{
    public ChangeWebhookStatusValidator() =>
        RuleFor(request => request.Status).Must(status => status is "ACTIVE" or "PAUSED")
            .WithMessage("Use ACTIVE or PAUSED.");
}
