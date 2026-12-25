using FluentValidation;
using ApplicationEntity = AlvorPay.Modules.Merchants.Domain.Application;

namespace AlvorPay.Modules.Merchants.Application.Applications;

internal sealed class RegisterApplicationValidator : AbstractValidator<RegisterApplication>
{
    public static readonly RegisterApplicationValidator Instance = new();

    private RegisterApplicationValidator() =>
        RuleFor(request => request.Name).NotEmpty().MaximumLength(ApplicationEntity.MaxNameLength);
}
