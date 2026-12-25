namespace AlvorPay.Modules.Webhooks.Application.Administration;

/// <summary>A new signing secret. This is the only moment when it is shown.</summary>
public sealed record NewSecret(Guid EndpointId, Guid SecretId, string Secret)
{
    /// <summary>Omits the secret, in case it is logged by mistake.</summary>
    public override string ToString() => $"Webhook secret {SecretId}";
}
