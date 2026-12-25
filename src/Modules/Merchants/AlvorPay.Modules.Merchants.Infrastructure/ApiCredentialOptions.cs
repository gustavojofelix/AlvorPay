using System.ComponentModel.DataAnnotations;
using AlvorPay.Modules.Merchants.Domain;

namespace AlvorPay.Modules.Merchants.Infrastructure;

public sealed class ApiCredentialOptions
{
    public const string SectionName = "ApiCredentials";

    /// <summary>
    /// The only kind of key this deployment issues and accepts. It has no default, so that a deployment
    /// never accepts live keys by accident.
    /// </summary>
    [Required]
    public CredentialEnvironment? Environment { get; set; }
}
