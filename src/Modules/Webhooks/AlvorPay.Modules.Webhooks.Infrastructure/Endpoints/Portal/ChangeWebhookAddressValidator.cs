using AlvorPay.Modules.Webhooks.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Endpoints.Portal;

public sealed class ChangeWebhookAddressValidator : Validator<ChangeWebhookAddressRequest>
{
    public ChangeWebhookAddressValidator() =>
        RuleFor(request => request.Url).NotEmpty().MaximumLength(WebhookEndpoint.MaxUrlLength);
}
