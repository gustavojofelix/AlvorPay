namespace AlvorPay.Modules.Webhooks.Infrastructure.Sending;

/// <summary>A webhook's name leads only to addresses that are not on the public internet.</summary>
public sealed class BlockedAddressException(string host) : Exception($"{host} has no public address.");
