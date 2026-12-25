using System.Net;
using System.Net.Sockets;

namespace AlvorPay.Modules.Webhooks.Infrastructure.Sending;

public static class WebhookHttpHandler
{
    /// <summary>
    /// Creates a handler that checks every address at the moment it connects, so a name that changes after
    /// registration cannot reach an internal system. It connects to the address it checked.
    /// </summary>
    /// <param name="resolve">Looks up a host name.</param>
    /// <param name="isAllowed">Decides whether an address may be contacted.</param>
    public static SocketsHttpHandler Create(
        Func<string, CancellationToken, Task<IPAddress[]>> resolve,
        Func<IPAddress, bool> isAllowed) => new()
        {
            AllowAutoRedirect = false,
            UseCookies = false,
            UseProxy = false,
            PooledConnectionLifetime = TimeSpan.FromMinutes(1),
            ConnectCallback = async (context, cancellationToken) =>
            {
                string host = context.DnsEndPoint.Host;
                IPAddress[] allowed = [.. (await resolve(host, cancellationToken)).Where(isAllowed)];
                if (allowed.Length == 0)
                {
                    throw new BlockedAddressException(host);
                }

                Socket socket = new(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
                try
                {
                    await socket.ConnectAsync(allowed, context.DnsEndPoint.Port, cancellationToken);
                    return new NetworkStream(socket, ownsSocket: true);
                }
                catch
                {
                    socket.Dispose();
                    throw;
                }
            },
        };
}
