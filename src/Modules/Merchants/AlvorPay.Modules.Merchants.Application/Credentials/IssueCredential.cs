using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Application.Credentials;

public sealed record IssueCredential(Guid ApplicationId, CredentialEnvironment Environment, Actor Actor)
{
    /// <summary>What the key may be used for. All that a key can do, unless you choose.</summary>
    public IReadOnlyList<string> Scopes { get; init; } = MerchantPermissions.ForApiKeys;
}
