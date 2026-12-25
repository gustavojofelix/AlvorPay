using AlvorPay.Modules.Audit.Contracts;
namespace AlvorPay.Modules.Merchants.Application.Credentials;

public sealed record RevokeCredential(Guid ApplicationId, Guid CredentialId, Actor Actor);
