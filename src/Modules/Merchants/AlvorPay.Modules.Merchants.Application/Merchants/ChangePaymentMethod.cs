using AlvorPay.Modules.Audit.Contracts;

namespace AlvorPay.Modules.Merchants.Application.Merchants;

public sealed record ChangePaymentMethod(Guid MerchantId, string Method, bool IsEnabled, Actor Actor);
