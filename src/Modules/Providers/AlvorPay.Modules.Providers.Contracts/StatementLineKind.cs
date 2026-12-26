namespace AlvorPay.Modules.Providers.Contracts;

public enum StatementLineKind
{
    /// <summary>Money that the provider collected from a customer.</summary>
    Collection,

    /// <summary>Money that the provider gave back to a customer.</summary>
    Refund,
}
