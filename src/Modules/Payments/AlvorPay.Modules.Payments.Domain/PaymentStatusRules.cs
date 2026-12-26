namespace AlvorPay.Modules.Payments.Domain;

/// <summary>The only status changes a payment can make.</summary>
public static class PaymentStatusRules
{
    private static readonly Dictionary<PaymentStatus, PaymentStatus[]> Allowed = new()
    {
        [PaymentStatus.Created] =
            [PaymentStatus.Pending, PaymentStatus.Failed, PaymentStatus.Cancelled, PaymentStatus.Expired],
        [PaymentStatus.Pending] =
        [
            PaymentStatus.Processing, PaymentStatus.Succeeded, PaymentStatus.Failed,
            PaymentStatus.Cancelled, PaymentStatus.Expired,
        ],
        [PaymentStatus.Processing] =
            [PaymentStatus.Succeeded, PaymentStatus.Failed, PaymentStatus.Expired, PaymentStatus.Cancelled],
        [PaymentStatus.Succeeded] = [],
        [PaymentStatus.Failed] = [],
        [PaymentStatus.Expired] = [],
        [PaymentStatus.Cancelled] = [],
    };

    public static bool IsFinal(this PaymentStatus status) => Allowed[status].Length == 0;

    public static bool CanBecome(this PaymentStatus from, PaymentStatus to) => Allowed[from].Contains(to);
}
