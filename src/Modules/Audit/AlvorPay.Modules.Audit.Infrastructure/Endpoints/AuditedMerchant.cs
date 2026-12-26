namespace AlvorPay.Modules.Audit.Infrastructure.Endpoints;

/// <param name="Name">Null when the merchant is not known any more.</param>
public sealed record AuditedMerchant(Guid Id, string? Name);
