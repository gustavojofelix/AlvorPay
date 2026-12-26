using AlvorPay.Modules.Identity.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Accounts;

public sealed class EmailValidator : Validator<EmailRequest>
{
    public EmailValidator() =>
        RuleFor(request => request.Email).NotEmpty().MaximumLength(User.MaxEmailLength);
}
