namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

/// <param name="Amount">In minor units: 15000 means 150.00 MZN.</param>
/// <param name="Currency">Such as <c>MZN</c>.</param>
public sealed record MoneyResponse(long Amount, string Currency);
