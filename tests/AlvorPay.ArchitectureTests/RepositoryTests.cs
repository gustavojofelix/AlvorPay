using System.Text.RegularExpressions;

namespace AlvorPay.ArchitectureTests;

public sealed partial class RepositoryTests
{
    [Fact]
    public void Source_projects_follow_the_module_boundaries()
    {
        Assert.NotEmpty(Repository.SourceProjects);
        Assert.Empty(ArchitectureRules.Check(Repository.SourceProjects));
    }

    [Fact]
    public void Every_source_and_test_project_is_in_the_solution()
    {
        string solution = File.ReadAllText(Path.Combine(Repository.Root, "AlvorPay.slnx")).Replace('\\', '/');
        IEnumerable<string> missing = new[] { "src", "tests" }
            .SelectMany(folder => Directory.EnumerateFiles(
                Path.Combine(Repository.Root, folder), "*.csproj", SearchOption.AllDirectories))
            .Select(path => Path.GetRelativePath(Repository.Root, path).Replace('\\', '/'))
            .Where(path => !solution.Contains(path, StringComparison.Ordinal));

        Assert.Empty(missing);
    }

    [Fact]
    public void Domain_and_contracts_never_use_floating_point()
    {
        IEnumerable<string> offenders = Repository.SourceProjects
            .Where(project => project.Name.EndsWith(".Domain", StringComparison.Ordinal)
                || project.Name.EndsWith(".Contracts", StringComparison.Ordinal))
            .SelectMany(project => Directory.EnumerateFiles(project.Directory, "*.cs", SearchOption.AllDirectories))
            .Where(path => !path.Replace('\\', '/').Contains("/obj/", StringComparison.Ordinal))
            .Where(path => FloatingPoint().IsMatch(File.ReadAllText(path)));

        Assert.Empty(offenders);
    }

    [Fact]
    public void Documented_dependencies_match_the_enforced_ones()
    {
        string document = File.ReadAllText(
            Path.Combine(Repository.Root, "docs", "architecture", "module-boundaries.md"));
        Dictionary<string, string[]> documented = TableRow().Matches(document)
            .Where(row => ArchitectureRules.AllowedModules.ContainsKey(row.Groups["module"].Value))
            .ToDictionary(
                row => row.Groups["module"].Value,
                row => row.Groups["allowed"].Value.Trim() == "None"
                    ? []
                    : row.Groups["allowed"].Value.Split(',', StringSplitOptions.TrimEntries));

        Assert.Equal(ArchitectureRules.AllowedModules.Keys.Order(), documented.Keys.Order());
        Assert.All(
            documented,
            row => Assert.Equal(ArchitectureRules.AllowedModules[row.Key].Order(), row.Value.Order()));
    }

    [GeneratedRegex(@"\b(float|double|Single|Double|Half)\b")]
    private static partial Regex FloatingPoint();

    [GeneratedRegex(@"^\| (?<module>\w+) \| (?<allowed>[^|]+) \|", RegexOptions.Multiline)]
    private static partial Regex TableRow();
}
