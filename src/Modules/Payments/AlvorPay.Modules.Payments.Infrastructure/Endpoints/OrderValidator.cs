using System.Text.RegularExpressions;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.Modules.Payments.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed partial class OrderValidator : Validator<OrderRequest>
{
    private const int MaxMetadataKeys = 20;
    private const int MaxMetadataKeyLength = 40;
    private const int MaxMetadataValueLength = 500;
    private const int MaxMinutes = 1440;

    public OrderValidator()
    {
        RuleFor(request => request.IdempotencyKey).MustBeIdempotencyKey();
        RuleFor(request => request.MerchantReference)
            .Must(reference => reference is not null && ReferenceFormat().IsMatch(reference))
            .WithMessage("Must have 1 to 100 letters, digits, dots, dashes, slashes or underscores.");
        RuleFor(request => request.Amount).GreaterThan(0).WithMessage("Must be greater than zero.");
        RuleFor(request => request.Currency)
            .Must(code => Currency.TryFromCode(code, out _)).WithMessage("Must be MZN.");
        RuleFor(request => request.Description).MustBeText(PaymentDetails.MaxDescriptionLength);
        RuleFor(request => request.CustomerName).MustBeText(PaymentDetails.MaxNameLength);
        RuleFor(request => request.CustomerEmail).EmailAddress().MustBeText(PaymentDetails.MaxEmailLength);
        RuleFor(request => request.ReturnUrl).Must(IsAddress).WithMessage("Must be an HTTPS address.");
        RuleFor(request => request.CancelUrl).Must(IsAddress).WithMessage("Must be an HTTPS address.");
        RuleFor(request => request.ExpiresInMinutes).InclusiveBetween(1, MaxMinutes)
            .WithMessage($"Must be from 1 to {MaxMinutes}.");
        RuleFor(request => request.Metadata)
            .Must(metadata => metadata is null || (metadata.Count <= MaxMetadataKeys && metadata.All(IsEntry)))
            .WithMessage(
                $"Can have up to {MaxMetadataKeys} keys of {MaxMetadataKeyLength} characters, "
                + $"with values of up to {MaxMetadataValueLength}.");
    }

    // PostgreSQL cannot store a null character, not even in JSON.
    private static bool IsEntry(KeyValuePair<string, string> entry) =>
        entry.Key.Length is > 0 and <= MaxMetadataKeyLength
        && entry.Value is { Length: <= MaxMetadataValueLength }
        && !entry.Key.Contains('\0', StringComparison.Ordinal)
        && !entry.Value.Contains('\0', StringComparison.Ordinal);

    private static bool IsAddress(string? text) =>
        text is null
        || (text.Length <= PaymentDetails.MaxUrlLength
            && Uri.TryCreate(text, UriKind.Absolute, out Uri? address)
            && address.Scheme == Uri.UriSchemeHttps
            && address.UserInfo.Length == 0);

    // Limited characters keep personal data and injected markup out of a field that is shown and logged.
    [GeneratedRegex(@"\A[A-Za-z0-9._/\-]{1,100}\z")]
    private static partial Regex ReferenceFormat();
}
