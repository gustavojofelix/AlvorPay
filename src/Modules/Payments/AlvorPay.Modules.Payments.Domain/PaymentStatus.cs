namespace AlvorPay.Modules.Payments.Domain;

/// <summary>See docs/architecture/payment-lifecycle.md for the meaning of each status.</summary>
public enum PaymentStatus
{
    Created,
    Pending,
    Processing,
    Succeeded,
    Failed,
    Expired,
    Cancelled,
}
