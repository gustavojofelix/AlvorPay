namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

/// <param name="Id">The credential.</param>
/// <param name="KeyId">The public part of the key.</param>
/// <param name="Environment"><c>SANDBOX</c> or <c>LIVE</c>.</param>
/// <param name="Scopes">What the key may be used for.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="LastUsedAt">Correct to about a minute.</param>
/// <param name="RevokedAt">When it stopped working.</param>
public sealed record KeyResponse(
    Guid Id,
    string KeyId,
    string Environment,
    IReadOnlyList<string> Scopes,
    DateTimeOffset CreatedAt,
    DateTimeOffset? LastUsedAt,
    DateTimeOffset? RevokedAt);
