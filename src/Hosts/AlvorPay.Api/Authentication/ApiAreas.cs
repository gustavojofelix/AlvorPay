using Microsoft.AspNetCore.Http;

namespace AlvorPay.Api.Authentication;

/// <summary>The parts of the API. The path decides which sign-in is accepted, so neither works in the other's part.</summary>
internal static class ApiAreas
{
    public const string Prefix = "/api/v1";

    private static readonly PathString Account = $"{Prefix}/auth";
    private static readonly PathString Portal = $"{Prefix}/portal";
    private static readonly PathString Admin = $"{Prefix}/admin";

    public static bool IsAccount(PathString path) => path.StartsWithSegments(Account);

    public static bool IsPortal(PathString path) => path.StartsWithSegments(Portal);

    public static bool IsAdmin(PathString path) => path.StartsWithSegments(Admin);

    /// <summary>True for people with a session cookie, false for applications with an API key.</summary>
    public static bool IsForPeople(PathString path) => IsAccount(path) || IsPortal(path) || IsAdmin(path);
}
