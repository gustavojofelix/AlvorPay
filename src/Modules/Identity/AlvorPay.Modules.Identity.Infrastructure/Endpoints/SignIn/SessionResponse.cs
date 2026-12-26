namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.SignIn;

/// <param name="User">Who is signed in.</param>
/// <param name="StaffRole">Null for everyone but Alvor staff.</param>
/// <param name="Permissions">What a staff member may do on the platform.</param>
/// <param name="Memberships">The merchants of this person. <c>GET /portal/merchants</c> adds their names.</param>
public sealed record SessionResponse(
    UserResponse User,
    string? StaffRole,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<SessionMembershipResponse> Memberships);
