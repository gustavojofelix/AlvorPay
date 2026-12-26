namespace AlvorPay.Modules.Reconciliation.Domain;

public enum MatchResult
{
    /// <summary>Both sides agree.</summary>
    Matched,

    /// <summary>AlvorPay says that the money moved. The provider does not list it.</summary>
    MissingAtProvider,

    /// <summary>The provider lists money that AlvorPay never asked for.</summary>
    Unexpected,

    /// <summary>The provider lists the same submission more than once.</summary>
    Duplicate,

    AmountMismatch,

    /// <summary>The provider says that the money moved. AlvorPay does not.</summary>
    StatusMismatch,

    /// <summary>Everything agrees except the provider's own reference.</summary>
    ReferenceMismatch,
}
