namespace AlvorPay.Modules.Merchants.Application;

/// <summary>Who performs an administrative action and from where, for the audit log.</summary>
public sealed record Actor(string Name, string Origin);
