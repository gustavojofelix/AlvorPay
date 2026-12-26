namespace AlvorPay.Modules.Identity.Contracts;

/// <summary>The person behind a session.</summary>
/// <param name="UserId">The user.</param>
/// <param name="SessionId">The session that proved it.</param>
/// <param name="IsComplete">False until the second factor is confirmed. Such a session may do nothing else.</param>
/// <param name="StaffPermissions">What the person may do as Alvor staff. Empty for everyone else.</param>
public sealed record AuthenticatedUser(
    Guid UserId,
    Guid SessionId,
    bool IsComplete,
    IReadOnlyList<string> StaffPermissions);
