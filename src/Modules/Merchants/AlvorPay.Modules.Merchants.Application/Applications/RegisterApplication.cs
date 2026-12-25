using AlvorPay.Modules.Audit.Contracts;
namespace AlvorPay.Modules.Merchants.Application.Applications;

public sealed record RegisterApplication(Guid MerchantId, string Name, Actor Actor);
