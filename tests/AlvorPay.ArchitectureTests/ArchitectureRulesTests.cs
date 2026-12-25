namespace AlvorPay.ArchitectureTests;

/// <summary>Proves that the rules catch violations, which matters while few modules exist.</summary>
public sealed class ArchitectureRulesTests
{
    private const string Module = "AlvorPay.Modules.";
    private const string Block = "AlvorPay.BuildingBlocks.";

    [Theory]
    [InlineData(Module + "Payments.Domain", Block + "Domain")]
    [InlineData(Module + "Payments.Contracts", Block + "Contracts")]
    [InlineData(Module + "Payments.Application", Module + "Payments.Domain")]
    [InlineData(Module + "Payments.Application", Module + "Providers.Contracts")]
    [InlineData(Module + "Payments.Infrastructure", Block + "Infrastructure")]
    [InlineData("AlvorPay.Api", Module + "Payments.Infrastructure")]
    public void Allowed_references_pass(string project, string reference) =>
        Assert.Empty(CheckReference(project, reference));

    [Theory]
    [InlineData(Module + "Payments.Application", Module + "Providers.Infrastructure")]
    [InlineData(Module + "Payments.Application", Module + "Providers.Application")]
    [InlineData(Module + "Payments.Domain", Module + "Providers.Contracts")]
    [InlineData(Module + "Payments.Contracts", Module + "Providers.Contracts")]
    [InlineData(Module + "Providers.Application", Module + "Payments.Contracts")]
    [InlineData(Module + "Audit.Application", Module + "Identity.Contracts")]
    [InlineData(Module + "Payments.Domain", Module + "Payments.Infrastructure")]
    [InlineData(Module + "Payments.Domain", Block + "Infrastructure")]
    [InlineData(Module + "Payments.Application", Block + "Infrastructure")]
    [InlineData(Module + "Payments.Application", Module + "Payments.Infrastructure")]
    [InlineData(Module + "Payments.Contracts", Module + "Payments.Domain")]
    [InlineData(Module + "Payments.Infrastructure", "AlvorPay.Api")]
    [InlineData(Block + "Infrastructure", Module + "Payments.Contracts")]
    [InlineData(Block + "Domain", Block + "Infrastructure")]
    [InlineData(Module + "Unapproved.Domain", Block + "Domain")]
    public void Forbidden_references_are_reported(string project, string reference) =>
        Assert.NotEmpty(CheckReference(project, reference));

    [Theory]
    [InlineData(Module + "Payments.Domain", "Any.Package")]
    [InlineData(Module + "Payments.Application", "Npgsql.EntityFrameworkCore.PostgreSQL")]
    [InlineData(Module + "Payments.Contracts", "Microsoft.EntityFrameworkCore")]
    [InlineData(Module + "Payments.Infrastructure", "RabbitMQ.Client")]
    [InlineData(Module + "Payments.Infrastructure", "MassTransit.RabbitMQ")]
    public void Forbidden_packages_are_reported(string project, string package) =>
        Assert.NotEmpty(ArchitectureRules.Check([new ProjectInfo(project, [], [package], [])]));

    [Fact]
    public void Circular_references_are_reported()
    {
        IReadOnlyList<string> violations = ArchitectureRules.Check(
        [
            new ProjectInfo("AlvorPay.Api", ["AlvorPay.Worker"], [], []),
            new ProjectInfo("AlvorPay.Worker", ["AlvorPay.Api"], [], []),
        ]);

        Assert.Contains(violations, violation => violation.StartsWith("Circular", StringComparison.Ordinal));
    }

    [Fact]
    public void Approved_module_dependencies_contain_no_cycle()
    {
        Dictionary<string, IReadOnlyList<string>> graph = ArchitectureRules.AllowedModules
            .ToDictionary(module => module.Key, module => (IReadOnlyList<string>)module.Value);

        Assert.Empty(ArchitectureRules.FindCycles(graph));
    }

    private static IReadOnlyList<string> CheckReference(string project, string reference) =>
        ArchitectureRules.Check([new ProjectInfo(project, [reference], [], [])]);
}
