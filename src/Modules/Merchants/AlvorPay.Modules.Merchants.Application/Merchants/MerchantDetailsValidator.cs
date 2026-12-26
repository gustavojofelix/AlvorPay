using System.Net.Mail;
using AlvorPay.Modules.Merchants.Domain;
using FluentValidation;

namespace AlvorPay.Modules.Merchants.Application.Merchants;

internal sealed class MerchantDetailsValidator : AbstractValidator<MerchantDetails>
{
    public static readonly MerchantDetailsValidator Instance = new();

    private MerchantDetailsValidator()
    {
        RuleFor(details => details.Name).NotEmpty().MaximumLength(Merchant.MaxNameLength);
        RuleFor(details => details.Profile.LegalName).MaximumLength(MerchantProfile.MaxNameLength);
        RuleFor(details => details.Profile.TaxNumber).Matches(@"\A[0-9]{9}\z")
            .WithMessage("The tax number (NUIT) must have nine digits.");
        RuleFor(details => details.Profile.Address).MaximumLength(MerchantProfile.MaxAddressLength);
        RuleFor(details => details.Profile.Website).MaximumLength(MerchantProfile.MaxAddressLength)
            .Must(text => text is null
                || (Uri.TryCreate(text, UriKind.Absolute, out Uri? address) && address.Scheme == Uri.UriSchemeHttps))
            .WithMessage("The website must be an address with https.");
        RuleFor(details => details.Profile.ContactName).MaximumLength(MerchantProfile.MaxNameLength);
        RuleFor(details => details.Profile.ContactEmail).MaximumLength(MerchantProfile.MaxEmailLength)
            .Must(text => text is null || MailAddress.TryCreate(text, out _))
            .WithMessage("The contact email address is not valid.");
        RuleFor(details => details.Profile.ContactPhone).Matches(@"\A[0-9]{8,15}\z")
            .WithMessage("The contact phone number must have 8 to 15 digits, with the country code.");
    }
}
