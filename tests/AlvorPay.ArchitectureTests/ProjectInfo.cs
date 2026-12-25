using System.Xml.Linq;

namespace AlvorPay.ArchitectureTests;

/// <summary>A source project with its direct project, package and framework references.</summary>
internal sealed record ProjectInfo(
    string Name,
    IReadOnlyList<string> Projects,
    IReadOnlyList<string> Packages,
    IReadOnlyList<string> Frameworks,
    string Directory = "")
{
    public static ProjectInfo Load(string path)
    {
        XDocument document = XDocument.Load(path);
        return new ProjectInfo(
            Path.GetFileNameWithoutExtension(path),
            [.. Includes(document, "ProjectReference")
                .Select(include => Path.GetFileNameWithoutExtension(include.Replace('\\', '/')))],
            [.. Includes(document, "PackageReference")],
            [.. Includes(document, "FrameworkReference")],
            Path.GetDirectoryName(path)!);
    }

    private static IEnumerable<string> Includes(XDocument document, string element) =>
        document.Descendants(element).Select(node => node.Attribute("Include")?.Value).OfType<string>();
}
