using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;

/// <summary>
/// One shared connection, opened when first needed and reopened after a failure. The client's own
/// recovery is off so that callers see each failure and repeat their work deliberately.
/// </summary>
public sealed class RabbitMqConnection(IOptions<RabbitMqOptions> options) : IAsyncDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private IConnection? _connection;

    /// <exception cref="BrokerUnavailableException">The connection cannot be opened.</exception>
    internal async Task<IConnection> GetAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (_connection is { IsOpen: true })
            {
                return _connection;
            }

            if (_connection is not null)
            {
                await _connection.DisposeAsync();
                _connection = null;
            }

            _connection = await CreateFactory(options.Value).CreateConnectionAsync(cancellationToken);
            return _connection;
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new BrokerUnavailableException("RabbitMQ cannot be reached.", exception);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
        }

        _gate.Dispose();
    }

    private static ConnectionFactory CreateFactory(RabbitMqOptions settings) => new()
    {
        HostName = settings.HostName,
        Port = settings.Port,
        VirtualHost = settings.VirtualHost,
        UserName = settings.UserName,
        Password = settings.Password,
        Ssl = new SslOption(settings.HostName, enabled: settings.UseTls),
        ClientProvidedName = AppDomain.CurrentDomain.FriendlyName,
        AutomaticRecoveryEnabled = false,
        TopologyRecoveryEnabled = false,
        RequestedConnectionTimeout = TimeSpan.FromSeconds(5),
    };
}
