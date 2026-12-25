namespace AlvorPay.BuildingBlocks.Domain.Results;

/// <summary>An expected failure. Clients branch on <paramref name="Code"/>, which must stay stable.</summary>
public sealed record Error(string Code, string Description, ErrorType Type);
