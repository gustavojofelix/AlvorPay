namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

/// <param name="Id">The credential.</param>
/// <param name="Key">The whole key. It is shown this once and cannot be read again.</param>
public sealed record CreatedKeyResponse(Guid Id, string Key);
