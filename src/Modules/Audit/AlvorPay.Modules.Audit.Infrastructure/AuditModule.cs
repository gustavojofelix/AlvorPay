using AlvorPay.BuildingBlocks.Infrastructure.Messaging;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Audit.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Modules.Audit.Infrastructure;

public static class AuditModule
{
    public const string RecordingQueue = "audit.administrative-actions";

    public static IServiceCollection AddAuditModule(this IServiceCollection services) =>
        services.AddModuleDbContext<AuditDbContext>(AuditDbContext.SchemaName);

    /// <summary>Adds the consumer that stores audit entries. Needed only by the worker.</summary>
    public static IServiceCollection AddAuditConsumers(this IServiceCollection services) =>
        services.AddIntegrationEventConsumer<
            AuditDbContext, AdministrativeActionPerformed, RecordAdministrativeAction>(RecordingQueue);
}
