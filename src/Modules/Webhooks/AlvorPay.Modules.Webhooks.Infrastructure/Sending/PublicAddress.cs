using System.Net;
using System.Net.Sockets;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Sending;

/// <summary>Recognises addresses on the public internet, so webhooks cannot reach internal systems.</summary>
public static class PublicAddress
{
    // Special-purpose ranges from the IANA registries.
    private static readonly IPNetwork[] BlockedIPv4 =
    [
        .. new[]
        {
            "0.0.0.0/8", "10.0.0.0/8", "100.64.0.0/10", "127.0.0.0/8", "169.254.0.0/16", "172.16.0.0/12",
            "192.0.0.0/24", "192.0.2.0/24", "192.88.99.0/24", "192.168.0.0/16", "198.18.0.0/15",
            "198.51.100.0/24", "203.0.113.0/24", "224.0.0.0/4", "240.0.0.0/4",
        }.Select(IPNetwork.Parse),
    ];

    private static readonly IPNetwork GlobalIPv6 = IPNetwork.Parse("2000::/3");

    // Includes tunnels such as 6to4 and Teredo, which can carry a private IPv4 address.
    private static readonly IPNetwork[] BlockedIPv6 =
        [.. new[] { "2001::/23", "2001:db8::/32", "2002::/16", "3fff::/20" }.Select(IPNetwork.Parse)];

    public static bool IsPublic(IPAddress address)
    {
        ArgumentNullException.ThrowIfNull(address);
        IPAddress actual = address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address;
        return actual.AddressFamily == AddressFamily.InterNetwork
            ? !Array.Exists(BlockedIPv4, network => network.Contains(actual))
            : GlobalIPv6.Contains(actual) && !Array.Exists(BlockedIPv6, network => network.Contains(actual));
    }
}
