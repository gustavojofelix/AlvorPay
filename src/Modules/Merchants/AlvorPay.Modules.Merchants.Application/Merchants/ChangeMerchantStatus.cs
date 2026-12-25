using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Application.Merchants;

public sealed record ChangeMerchantStatus(Guid MerchantId, MerchantStatus Status, Actor Actor);
