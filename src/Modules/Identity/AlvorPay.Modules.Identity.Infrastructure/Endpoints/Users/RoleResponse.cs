namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

/// <param name="Kind"><c>STAFF</c> or <c>MERCHANT</c>.</param>
/// <param name="Name">The role.</param>
/// <param name="Permissions">What it allows.</param>
public sealed record RoleResponse(string Kind, string Name, IReadOnlyList<string> Permissions);
