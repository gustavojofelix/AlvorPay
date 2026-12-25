namespace AlvorPay.BuildingBlocks.Domain.Monetary;

public sealed class CurrencyMismatchException(Currency left, Currency right)
    : InvalidOperationException($"Cannot combine amounts in {left} and {right}.");
