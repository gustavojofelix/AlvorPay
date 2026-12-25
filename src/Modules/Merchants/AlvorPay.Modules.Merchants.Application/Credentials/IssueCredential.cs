using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Application.Credentials;

public sealed record IssueCredential(Guid ApplicationId, CredentialEnvironment Environment, Actor Actor);
