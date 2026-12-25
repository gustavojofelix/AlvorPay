namespace AlvorPay.Modules.Payments.Application;

public enum SaveOutcome
{
    Saved,

    /// <summary>Someone else changed the payment first. Load it again before deciding anything.</summary>
    ChangedByAnother,

    /// <summary>The provider reference already belongs to another payment.</summary>
    DuplicateProviderReference,
}
