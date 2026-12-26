namespace AlvorPay.Modules.Providers.Contracts;

/// <summary>A message that claims to come from a provider. Nothing in it is true until it is verified.</summary>
/// <param name="Headers">The HTTP headers, with names that ignore case.</param>
/// <param name="Body">The exact bytes that arrived, because signatures cover them.</param>
public sealed record ProviderCallback(IReadOnlyDictionary<string, string> Headers, ReadOnlyMemory<byte> Body);
