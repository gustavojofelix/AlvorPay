namespace AlvorPay.BuildingBlocks.Infrastructure.Tenancy;

public sealed class TenantViolationException(string entity)
    : InvalidOperationException($"The current scope may not change this {entity}.");
