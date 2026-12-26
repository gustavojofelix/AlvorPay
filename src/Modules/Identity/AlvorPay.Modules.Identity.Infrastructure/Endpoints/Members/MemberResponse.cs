namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Members;

/// <param name="UserId">The person.</param>
/// <param name="Name">Their name.</param>
/// <param name="Email">Their address.</param>
/// <param name="Role">Their role for this merchant.</param>
/// <param name="Status"><c>INVITED</c>, <c>ACTIVE</c> or <c>DISABLED</c>.</param>
/// <param name="AddedAt">When they were added.</param>
public sealed record MemberResponse(
    Guid UserId,
    string Name,
    string Email,
    string Role,
    string Status,
    DateTimeOffset AddedAt);
