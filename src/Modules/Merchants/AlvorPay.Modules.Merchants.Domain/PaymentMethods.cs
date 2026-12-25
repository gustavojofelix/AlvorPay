namespace AlvorPay.Modules.Merchants.Domain;

/// <summary>The payment methods that can be enabled. A test keeps them equal to those in Payments.</summary>
public static class PaymentMethods
{
    public static IReadOnlyList<string> All { get; } = ["MPESA", "EMOLA", "VISA", "MASTERCARD"];
}
