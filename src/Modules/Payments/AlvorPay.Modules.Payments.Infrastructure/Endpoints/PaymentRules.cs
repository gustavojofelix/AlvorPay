using System.Text.RegularExpressions;
using FluentValidation;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

/// <summary>Validation that several requests share.</summary>
internal static partial class PaymentRules
{
    public static void MustBeIdempotencyKey<T>(this IRuleBuilder<T, string?> rule) => rule
        .Must(key => key is not null && IdempotencyKeyFormat().IsMatch(key))
        .WithMessage("The Idempotency-Key header must have 1 to 100 visible characters.");

    public static void MustBePhoneNumber<T>(this IRuleBuilder<T, string?> rule) => rule
        .Must(number => number is not null && PhoneNumberFormat().IsMatch(number))
        .WithMessage("Must be a Mozambican mobile number, such as 258841234567.");

    /// <summary>Optional text for people. Control characters could forge lines in a log or an email.</summary>
    public static void MustBeText<T>(this IRuleBuilder<T, string?> rule, int maxLength) => rule
        .Must(text => text is null || (text.Length <= maxLength && !text.Any(char.IsControl)))
        .WithMessage($"Must have at most {maxLength} characters, all of them printable.");

    [GeneratedRegex(@"\A[\x21-\x7E]{1,100}\z")]
    private static partial Regex IdempotencyKeyFormat();

    [GeneratedRegex(@"\A2588[2-7][0-9]{7}\z")]
    private static partial Regex PhoneNumberFormat();
}
