namespace AlvorPay.Modules.Providers.Contracts;

/// <summary>Optional operations that a provider is verified to support.</summary>
/// <param name="StatusQuery">It reports the status of a submission.</param>
/// <param name="Cancellation">It can stop a payment that waits for the customer.</param>
/// <param name="FullRefund">It can give back the whole amount.</param>
/// <param name="PartialRefund">It can give back a part.</param>
/// <param name="Callbacks">It sends results that can be authenticated.</param>
/// <param name="Statements">It reports what it moved, for reconciliation.</param>
public sealed record ProviderCapabilities(
    bool StatusQuery,
    bool Cancellation = false,
    bool FullRefund = false,
    bool PartialRefund = false,
    bool Callbacks = false,
    bool Statements = false);
