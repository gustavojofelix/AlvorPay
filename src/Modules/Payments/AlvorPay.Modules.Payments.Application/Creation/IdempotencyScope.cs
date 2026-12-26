namespace AlvorPay.Modules.Payments.Application.Creation;

internal sealed record IdempotencyScope(Guid MerchantId, Guid ApplicationId, string Operation, string Key);
