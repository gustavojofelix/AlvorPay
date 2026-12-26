using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints;

/// <param name="Id">The merchant.</param>
/// <param name="Name">The name that customers see.</param>
/// <param name="Status"><c>ACTIVE</c> or <c>SUSPENDED</c>.</param>
/// <param name="Verification"><c>NOT_SUBMITTED</c>, <c>SUBMITTED</c>, <c>VERIFIED</c> or <c>REJECTED</c>.</param>
/// <param name="VerificationNote">What Alvor said about the last decision.</param>
/// <param name="PaymentMethods">The methods that Alvor enabled.</param>
/// <param name="Currencies">The currencies of new payments.</param>
/// <param name="Profile">Business and contact details.</param>
/// <param name="Limits">Limits in minor units. Null means no limit.</param>
/// <param name="CreatedAt">When it was registered.</param>
/// <param name="UpdatedAt">When it last changed.</param>
public sealed record MerchantResponse(
    Guid Id,
    string Name,
    string Status,
    string Verification,
    string? VerificationNote,
    IReadOnlyList<string> PaymentMethods,
    IReadOnlyList<string> Currencies,
    MerchantProfile Profile,
    PaymentLimits Limits,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    private static readonly string[] SupportedCurrencies = [Currency.Mzn.Code];

    internal static MerchantResponse From(Merchant merchant) => new(
        merchant.Id,
        merchant.Name,
        merchant.Status.ToText(),
        merchant.Verification.ToText(),
        merchant.VerificationNote,
        merchant.PaymentMethods,
        SupportedCurrencies,
        merchant.Profile,
        merchant.Limits,
        merchant.CreatedAt,
        merchant.UpdatedAt);
}
