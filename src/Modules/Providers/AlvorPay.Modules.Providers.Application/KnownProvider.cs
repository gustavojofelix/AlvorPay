namespace AlvorPay.Modules.Providers.Application;

/// <param name="Code">Stored with payments, so it must never change.</param>
/// <param name="Name">For people.</param>
/// <param name="Methods">The payment methods it is meant for.</param>
/// <param name="Readiness">Whether AlvorPay can use it.</param>
/// <param name="Note">What is missing.</param>
public sealed record KnownProvider(
    string Code,
    string Name,
    IReadOnlyList<string> Methods,
    ProviderReadiness Readiness,
    string Note);
