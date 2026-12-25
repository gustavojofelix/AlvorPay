using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Application;

public sealed record CredentialLookup(ApiCredential Credential, MerchantStatus MerchantStatus);
