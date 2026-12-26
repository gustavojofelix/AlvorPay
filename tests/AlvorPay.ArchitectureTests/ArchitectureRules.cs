using System.Text.RegularExpressions;

namespace AlvorPay.ArchitectureTests;

/// <summary>
/// The rules in docs/architecture/module-boundaries.md. They work on project references, so a broken
/// rule is reported even when no code uses the reference yet.
/// </summary>
internal static partial class ArchitectureRules
{
    private const string BuildingBlocks = "AlvorPay.BuildingBlocks.";

    private static readonly string[] Layers = ["Domain", "Application", "Infrastructure", "Contracts", "Tests"];

    private static readonly string[] HostNames = ["AlvorPay.Admin", "AlvorPay.Api", "AlvorPay.Worker"];

    // Prefixes of packages that tie code to a database, broker or web framework.
    private static readonly string[] TechnicalPackages =
        ["Microsoft.EntityFrameworkCore", "Npgsql", "RabbitMQ", "Microsoft.AspNetCore", "FastEndpoints", "OpenTelemetry"];

    /// <summary>Which other modules' contracts each module may use. Must match the documented table.</summary>
    public static IReadOnlyDictionary<string, string[]> AllowedModules { get; } = new Dictionary<string, string[]>
    {
        ["Identity"] = ["Audit"],
        ["Merchants"] = ["Identity", "Audit"],
        ["Payments"] = ["Merchants", "Providers", "Audit"],
        ["Providers"] = ["Merchants", "Audit"],
        ["Webhooks"] = ["Payments", "Merchants", "Audit"],
        ["Reconciliation"] = ["Payments", "Providers", "Audit"],
        ["Billing"] = ["Merchants", "Audit"],
        ["Audit"] = [],
    };

    public static IReadOnlyList<string> Check(IReadOnlyCollection<ProjectInfo> projects)
    {
        List<string> violations = [];
        foreach (ProjectInfo project in projects)
        {
            violations.AddRange(CheckProject(project).Select(problem => $"{project.Name}: {problem}"));
        }

        Dictionary<string, IReadOnlyList<string>> graph =
            projects.ToDictionary(project => project.Name, project => project.Projects);
        violations.AddRange(FindCycles(graph).Select(cycle => $"Circular reference: {cycle}"));
        return violations;
    }

    public static IReadOnlyList<string> FindCycles(IReadOnlyDictionary<string, IReadOnlyList<string>> graph)
    {
        List<string> cycles = [];
        HashSet<string> finished = [];
        foreach (string node in graph.Keys)
        {
            Visit(node, []);
        }

        return cycles;

        void Visit(string node, List<string> path)
        {
            int start = path.IndexOf(node);
            if (start >= 0)
            {
                cycles.Add(string.Join(" -> ", path.Skip(start).Append(node)));
                return;
            }

            if (finished.Contains(node) || !graph.TryGetValue(node, out IReadOnlyList<string>? targets))
            {
                return;
            }

            path.Add(node);
            foreach (string target in targets)
            {
                Visit(target, path);
            }

            path.RemoveAt(path.Count - 1);
            finished.Add(node);
        }
    }

    private static IEnumerable<string> CheckProject(ProjectInfo project)
    {
        if (project.Packages.Any(package => package.StartsWith("MassTransit", StringComparison.Ordinal)))
        {
            yield return "MassTransit is not used (ADR-009).";
        }

        if (project.Packages.Contains("RabbitMQ.Client") && project.Name != BuildingBlocks + "Infrastructure")
        {
            yield return "only the Infrastructure building block may use the RabbitMQ client (ADR-009).";
        }

        IEnumerable<string> problems;
        if (HostNames.Contains(project.Name))
        {
            problems = [];
        }
        else if (project.Name.StartsWith(BuildingBlocks, StringComparison.Ordinal))
        {
            problems = CheckBuildingBlock(project);
        }
        else if (ModuleName().Match(project.Name) is { Success: true } match)
        {
            problems = CheckModule(project, match.Groups["module"].Value, match.Groups["layer"].Value);
        }
        else
        {
            problems = ["the name is not a host, building block or module project."];
        }

        foreach (string problem in problems)
        {
            yield return problem;
        }
    }

    private static IEnumerable<string> CheckBuildingBlock(ProjectInfo project)
    {
        foreach (string reference in project.Projects)
        {
            if (!reference.StartsWith(BuildingBlocks, StringComparison.Ordinal))
            {
                yield return $"a building block must not reference {reference}.";
            }
        }

        string block = project.Name[BuildingBlocks.Length..];
        if (block is "Domain" or "Contracts"
            && project.Projects.Count + project.Packages.Count + project.Frameworks.Count > 0)
        {
            yield return "this building block must have no dependencies, because domain code relies on it.";
        }
    }

    private static IEnumerable<string> CheckModule(ProjectInfo project, string module, string layer)
    {
        if (!AllowedModules.TryGetValue(module, out string[]? allowedModules))
        {
            yield return $"{module} is not an approved module (ADR-002).";
            yield break;
        }

        if (!Layers.Contains(layer))
        {
            yield return $"{layer} is not an approved layer (ADR-002).";
            yield break;
        }

        foreach (string reference in project.Projects)
        {
            if (!IsAllowedReference(reference, module, layer, allowedModules))
            {
                yield return $"must not reference {reference}.";
            }
        }

        if (layer == "Domain" && project.Packages.Count + project.Frameworks.Count > 0)
        {
            yield return "a Domain project must not use packages or frameworks.";
        }

        if (layer is "Application" or "Contracts")
        {
            foreach (string package in project.Packages.Where(IsTechnical))
            {
                yield return $"must not use the package {package}.";
            }

            if (project.Frameworks.Count > 0)
            {
                yield return "must not use a framework reference.";
            }
        }
    }

    private static bool IsAllowedReference(string reference, string module, string layer, string[] allowedModules)
    {
        if (reference.StartsWith(BuildingBlocks, StringComparison.Ordinal))
        {
            string block = reference[BuildingBlocks.Length..];
            return layer switch
            {
                "Domain" => block == "Domain",
                "Contracts" or "Application" => block is "Domain" or "Contracts",
                _ => true,
            };
        }

        Match target = ModuleName().Match(reference);
        if (!target.Success)
        {
            return false;
        }

        string targetModule = target.Groups["module"].Value;
        string targetLayer = target.Groups["layer"].Value;
        if (targetModule != module)
        {
            return targetLayer == "Contracts"
                && (layer is "Application" or "Infrastructure" or "Tests")
                && allowedModules.Contains(targetModule);
        }

        return layer switch
        {
            "Application" => targetLayer is "Domain" or "Contracts",
            "Infrastructure" => targetLayer is "Application" or "Domain" or "Contracts",
            "Tests" => true,
            _ => false,
        };
    }

    private static bool IsTechnical(string package) =>
        TechnicalPackages.Any(prefix => package.StartsWith(prefix, StringComparison.Ordinal));

    [GeneratedRegex(@"^AlvorPay\.Modules\.(?<module>\w+)\.(?<layer>\w+)$")]
    private static partial Regex ModuleName();
}
