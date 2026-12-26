using AlvorPay.Modules.Webhooks.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class RegisterWebhookValidator : Validator<RegisterWebhookRequest>
{
    public RegisterWebhookValidator()
    {
        RuleFor(request => request.ApplicationId).NotEmpty();
        RuleFor(request => request.Url).NotEmpty().MaximumLength(WebhookEndpoint.MaxUrlLength);
        When(request => request.Events is not null, () => RuleFor(request => request.Events).MustBeEvents());
    }
}
