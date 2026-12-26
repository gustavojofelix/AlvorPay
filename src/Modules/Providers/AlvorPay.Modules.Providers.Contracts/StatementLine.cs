using AlvorPay.BuildingBlocks.Domain.Monetary;

namespace AlvorPay.Modules.Providers.Contracts;

/// <summary>One movement of money according to the provider, whatever format its statement has.</summary>
/// <param name="EntryId">The provider's ID of the line.</param>
/// <param name="Reference">AlvorPay's reference as the provider knows it. It can be one that AlvorPay never sent.</param>
public sealed record StatementLine(
    string EntryId,
    StatementLineKind Kind,
    string Reference,
    string? ProviderReference,
    Money Amount,
    DateTimeOffset OccurredAt);
