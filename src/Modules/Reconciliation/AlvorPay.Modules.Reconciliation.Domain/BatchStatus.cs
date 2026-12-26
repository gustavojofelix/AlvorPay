namespace AlvorPay.Modules.Reconciliation.Domain;

public enum BatchStatus
{
    /// <summary>Waiting for the worker or for the provider's statement.</summary>
    Pending,

    /// <summary>Compared. Its open discrepancies need a person.</summary>
    Completed,

    /// <summary>The provider gave no statement.</summary>
    Failed,

    /// <summary>A later batch compared the same day again and replaced this one.</summary>
    Superseded,
}
