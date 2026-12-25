using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;
using AlvorPay.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using RabbitMQ.Client;
using Testcontainers.RabbitMq;

namespace AlvorPay.IntegrationTests.Support;

/// <summary>
/// The production messaging components with a database and broker virtual host of their own, so tests
/// running at the same time cannot affect each other.
/// </summary>
public sealed class MessagingHarness : IAsyncDisposable
{
    public const string Queue = "tests.things";

    private readonly IHost _host;
    private readonly ConnectionFactory _brokerFactory;

    private MessagingHarness(IHost host, ConnectionFactory brokerFactory)
    {
        _host = host;
        _brokerFactory = brokerFactory;
    }

    public HandlerScript Script => _host.Services.GetRequiredService<HandlerScript>();

    public IServiceProvider Services => _host.Services;

    public static async Task<MessagingHarness> StartAsync(
        Containers containers,
        bool dispatch = false,
        bool consume = false,
        RabbitMqContainer? broker = null,
        bool startHost = true)
    {
        broker ??= containers.RabbitMq;
        string name = $"t{Guid.NewGuid():N}";
        ConnectionFactory brokerFactory = new() { Uri = new Uri(broker.GetConnectionString()), VirtualHost = name };
        await RunAsync(broker, "rabbitmqctl", "add_vhost", name);
        await RunAsync(
            broker, "rabbitmqctl", "set_permissions", "-p", name, brokerFactory.UserName, ".*", ".*", ".*");

        HostApplicationBuilder builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            DisableDefaults = true,
        });
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["RabbitMq:HostName"] = brokerFactory.HostName,
            ["RabbitMq:Port"] = brokerFactory.Port.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["RabbitMq:UserName"] = brokerFactory.UserName,
            ["RabbitMq:Password"] = brokerFactory.Password,
            ["RabbitMq:VirtualHost"] = name,
            ["Messaging:OutboxPollingInterval"] = "00:00:00.1",
            ["Messaging:ReconnectDelay"] = "00:00:00.3",
            ["Messaging:ConsumerRetryDelays:0"] = "00:00:00.1",
            ["Messaging:ConsumerRetryDelays:1"] = "00:00:00.2",
        });
        string connectionString =
            new NpgsqlConnectionStringBuilder(containers.Postgres.GetConnectionString()) { Database = name }
                .ConnectionString;
        builder.Services.AddDbContext<TestDbContext>(options => options.UseNpgsql(connectionString));
        builder.Services.AddSingleton<HandlerScript>();
        builder.Services.AddScoped<ThingHappenedHandler>();
        builder.Services.AddRabbitMqMessaging(builder.Configuration);
        builder.Services.AddTenancy();
        builder.Services.AddOutbox<TestDbContext>();
        if (dispatch)
        {
            builder.Services.AddOutboxDispatcher<TestDbContext>();
        }
        else
        {
            builder.Services.AddSingleton<OutboxProcessor<TestDbContext>>();
        }

        if (consume)
        {
            builder.Services.AddIntegrationEventConsumer<TestDbContext, ThingHappened, ThingHappenedHandler>(Queue);
        }

        MessagingHarness harness = new(builder.Build(), brokerFactory);
        await harness.QueryAsync(context => context.Database.EnsureCreatedAsync());
        if (!startHost)
        {
            return harness;
        }

        await harness._host.StartAsync();
        if (consume)
        {
            await harness.WaitForAsync(async () => await harness.HasConsumerAsync());
        }

        return harness;
    }

    public static async Task RunAsync(RabbitMqContainer broker, params string[] command)
    {
        DotNet.Testcontainers.Containers.ExecResult result = await broker.ExecAsync(command);
        Assert.True(result.ExitCode == 0, $"{string.Join(' ', command)} failed: {result.Stderr}");
    }

    /// <summary>Saves an event through the outbox, as a module would.</summary>
    public Task AddToOutboxAsync(params ThingHappened[] events) => QueryAsync(async (context, services) =>
    {
        IOutbox outbox = services.GetRequiredService<Outbox<TestDbContext>>();
        foreach (ThingHappened integrationEvent in events)
        {
            outbox.Add(integrationEvent);
        }

        return await context.SaveChangesAsync();
    });

    public Task PublishAsync(ReadOnlyMemory<byte> body, string? messageId = null) =>
        Services.GetRequiredService<IMessagePublisher>().PublishAsync(
            new BrokerMessage(
                RabbitMqTopology.EventsExchange,
                "tests.thing-happened.v1",
                messageId,
                "tests.thing-happened",
                1,
                body,
                DateTimeOffset.UtcNow,
                null),
            TestContext.Current.CancellationToken);

    public Task<T> QueryAsync<T>(Func<TestDbContext, Task<T>> query) => QueryAsync((context, _) => query(context));

    public async Task<T> QueryAsync<T>(Func<TestDbContext, IServiceProvider, Task<T>> query)
    {
        await using AsyncServiceScope scope = Services.CreateAsyncScope();
        return await query(scope.ServiceProvider.GetRequiredService<TestDbContext>(), scope.ServiceProvider);
    }

    public Task<int> CountEffectsAsync() => QueryAsync(context => context.Effects.CountAsync());

    public Task<int> CountInboxAsync() =>
        QueryAsync(context => context.Set<BuildingBlocks.Infrastructure.Messaging.Inbox.InboxMessage>().CountAsync());

    public Task<List<OutboxMessage>> ReadOutboxAsync() =>
        QueryAsync(context => context.Set<OutboxMessage>().AsNoTracking().OrderBy(m => m.OccurredAt).ToListAsync());

    public async Task<uint> CountMessagesAsync(string queue)
    {
        await using IConnection connection = await _brokerFactory.CreateConnectionAsync();
        await using IChannel channel = await connection.CreateChannelAsync();
        return await channel.MessageCountAsync(queue);
    }

    public async Task<BasicGetResult?> TakeMessageAsync(string queue)
    {
        await using IConnection connection = await _brokerFactory.CreateConnectionAsync();
        await using IChannel channel = await connection.CreateChannelAsync();
        return await channel.BasicGetAsync(queue, autoAck: true);
    }

    public async Task WaitForAsync(Func<Task<bool>> condition)
    {
        using CancellationTokenSource timeout =
            CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(30));
        while (!await condition())
        {
            await Task.Delay(50, timeout.Token);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _host.StopAsync();
        if (_host is IAsyncDisposable disposable)
        {
            await disposable.DisposeAsync();
        }
    }

    private async Task<bool> HasConsumerAsync()
    {
        try
        {
            await using IConnection connection = await _brokerFactory.CreateConnectionAsync();
            await using IChannel channel = await connection.CreateChannelAsync();
            return await channel.ConsumerCountAsync(Queue) > 0;
        }
        catch (RabbitMQ.Client.Exceptions.OperationInterruptedException)
        {
            return false;
        }
    }
}
