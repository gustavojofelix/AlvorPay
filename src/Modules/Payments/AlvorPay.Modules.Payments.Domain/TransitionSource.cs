namespace AlvorPay.Modules.Payments.Domain;

/// <summary>What caused a status change.</summary>
public enum TransitionSource
{
    Api,
    Submission,
    StatusCheck,
    TimeLimit,
}
