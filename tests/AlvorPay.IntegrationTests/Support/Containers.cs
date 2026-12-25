using AlvorPay.IntegrationTests.Support;
using Testcontainers.PostgreSql;
using Testcontainers.RabbitMq;

[assembly: AssemblyFixture(typeof(Containers))]

namespace AlvorPay.IntegrationTests.Support;

/// <summary>PostgreSQL and RabbitMQ containers shared by every test, using the versions we deploy.</summary>
public sealed class Containers : IAsyncLifetime
{
    public PostgreSqlContainer Postgres { get; } = new PostgreSqlBuilder("postgres:18.7-alpine").Build();

    public RabbitMqContainer RabbitMq { get; } = CreateRabbitMq();

    public static RabbitMqContainer CreateRabbitMq() =>
        new RabbitMqBuilder("rabbitmq:4.4.2-management-alpine").Build();

    public async ValueTask InitializeAsync() =>
        await Task.WhenAll(Postgres.StartAsync(), RabbitMq.StartAsync());

    public async ValueTask DisposeAsync()
    {
        await Postgres.DisposeAsync();
        await RabbitMq.DisposeAsync();
    }
}
