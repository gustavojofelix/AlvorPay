using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ChangePaymentMethodValidator : Validator<ChangePaymentMethodRequest>
{
    public ChangePaymentMethodValidator() => RuleFor(request => request.IsEnabled).NotNull();
}
