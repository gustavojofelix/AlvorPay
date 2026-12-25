using System.Text.RegularExpressions;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed partial class CreatePaymentValidator : Validator<CreatePaymentRequest>
{
    public CreatePaymentValidator()
    {
        RuleFor(request => request.IdempotencyKey)
            .Must(key => key is not null && IdempotencyKeyFormat().IsMatch(key))
            .WithMessage("The Idempotency-Key header must have 1 to 100 visible characters.");
        RuleFor(request => request.MerchantReference)
            .Must(reference => reference is not null && ReferenceFormat().IsMatch(reference))
            .WithMessage("Must have 1 to 100 letters, digits, dots, dashes, slashes or underscores.");
        RuleFor(request => request.Amount).GreaterThan(0).WithMessage("Must be greater than zero.");
        RuleFor(request => request.Currency)
            .Must(code => Currency.TryFromCode(code, out _)).WithMessage("Must be MZN.");
        RuleFor(request => request.Method)
            .Must(method => ParseMethod(method) is not null)
            .WithMessage("Must be MPESA, EMOLA, VISA or MASTERCARD.");
        RuleFor(request => request.CustomerPhoneNumber)
            .Must(number => number is not null && PhoneNumberFormat().IsMatch(number))
            .WithMessage("Must be a Mozambican mobile number, such as 258841234567.");
    }

    /// <returns>Null unless the text is exactly one of the documented values.</returns>
    internal static PaymentMethod? ParseMethod(string? text) => text switch
    {
        "MPESA" => PaymentMethod.Mpesa,
        "EMOLA" => PaymentMethod.Emola,
        "VISA" => PaymentMethod.Visa,
        "MASTERCARD" => PaymentMethod.Mastercard,
        _ => null,
    };

    [GeneratedRegex(@"\A[\x21-\x7E]{1,100}\z")]
    private static partial Regex IdempotencyKeyFormat();

    // Limited characters keep personal data and injected markup out of a field that is shown and logged.
    [GeneratedRegex(@"\A[A-Za-z0-9._/\-]{1,100}\z")]
    private static partial Regex ReferenceFormat();

    [GeneratedRegex(@"\A2588[2-7][0-9]{7}\z")]
    private static partial Regex PhoneNumberFormat();
}
