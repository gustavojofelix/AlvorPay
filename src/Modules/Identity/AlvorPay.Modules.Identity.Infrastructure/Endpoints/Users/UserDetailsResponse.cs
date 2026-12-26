namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed record UserDetailsResponse(
    Guid Id,
    string Name,
    string Email,
    string Status,
    string? StaffRole,
    bool HasSecondFactor,
    DateTimeOffset CreatedAt);
