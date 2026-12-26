using AlvorPay.Modules.Providers.Infrastructure.Persistence;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Providers.Infrastructure.Endpoints;

public sealed class ChangeAvailabilityValidator : Validator<ChangeAvailabilityRequest>
{
    public ChangeAvailabilityValidator()
    {
        RuleFor(request => request.IsEnabled).NotNull();
        RuleFor(request => request.Note).MaximumLength(ProviderSettingConfiguration.MaxNoteLength);
        RuleFor(request => request.Note).NotEmpty().When(request => request.IsEnabled is false);
    }
}
