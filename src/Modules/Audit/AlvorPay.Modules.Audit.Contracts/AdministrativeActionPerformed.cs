using AlvorPay.BuildingBlocks.Contracts;

namespace AlvorPay.Modules.Audit.Contracts;

/// <summary>
/// An action to record in the audit log. Add it to the outbox in the same transaction as the action, so
/// neither can be saved without the other. Never include secrets or full personal data.
/// </summary>
[IntegrationEvent("audit.administrative-action-performed", 1)]
public sealed record AdministrativeActionPerformed : IntegrationEvent
{
    /// <summary>Who acted, such as <c>admin-cli:maria</c>.</summary>
    public required string Actor { get; init; }

    /// <summary>Where the action came from, such as a computer name or address.</summary>
    public required string Origin { get; init; }

    /// <summary>What was done, such as <c>merchant.suspended</c>.</summary>
    public required string Action { get; init; }

    public required string ResourceType { get; init; }

    public required Guid ResourceId { get; init; }

    public string? IpAddress { get; init; }

    /// <summary>The trace of the request, to find its logs.</summary>
    public string? CorrelationId { get; init; }

    /// <summary>What changed, as short values without secrets or personal data.</summary>
    public IReadOnlyDictionary<string, string>? Details { get; init; }
}
