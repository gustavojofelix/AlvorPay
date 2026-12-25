using AlvorPay.Modules.Merchants.Domain;
using FluentValidation;

namespace AlvorPay.Modules.Merchants.Application.Merchants;

internal sealed class RegisterMerchantValidator : AbstractValidator<RegisterMerchant>
{
    public static readonly RegisterMerchantValidator Instance = new();

    private RegisterMerchantValidator() =>
        RuleFor(request => request.Name).NotEmpty().MaximumLength(Merchant.MaxNameLength);
}
