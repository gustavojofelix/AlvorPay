namespace AlvorPay.Modules.Providers.Contracts;

/// <param name="EventId">The provider's ID of the message, which repeats of it share.</param>
/// <param name="Reference">AlvorPay's reference of the submission that it is about.</param>
/// <param name="Result">What the provider says.</param>
public sealed record VerifiedCallback(string EventId, string Reference, ProviderResult Result);
