using AlvorPay.BuildingBlocks.Domain.Monetary;

namespace AlvorPay.Modules.Providers.Contracts;

/// <param name="Reference">AlvorPay's unique reference for this attempt. It never changes.</param>
/// <param name="CustomerPhoneNumber">International format without a plus sign. Personal data: never log it.</param>
public sealed record PaymentSubmission(string Reference, string Method, Money Amount, string CustomerPhoneNumber)
{
    /// <summary>Leaves out the phone number, so a submission that is logged by mistake does not leak it.</summary>
    public override string ToString() => $"Submission {Reference}";
}
