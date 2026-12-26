namespace AlvorPay.Modules.Audit.Contracts;

/// <summary>Who performs an administrative action and from where, for the audit log.</summary>
/// <param name="Name">A stable name, such as <c>user:{ID}</c>. Never an email address.</param>
/// <param name="Origin">The program or computer that the action came from.</param>
/// <param name="IpAddress">The network address, when the action came over the network.</param>
public sealed record Actor(string Name, string Origin, string? IpAddress = null)
{
    public static Actor User(Guid userId, string? ipAddress) => new($"user:{userId}", "portal", ipAddress);

    public static Actor Application(Guid applicationId, string? ipAddress) =>
        new($"application:{applicationId}", "api", ipAddress);
}
