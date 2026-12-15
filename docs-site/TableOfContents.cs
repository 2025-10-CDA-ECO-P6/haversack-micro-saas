using System.Text;

namespace Haversack.DocsSite;

/// <summary>
/// Writes the navigation: one entry per section in the bar, and a side list per section. The
/// "modern" template builds the breadcrumb from the nearest toc.yml, so a single one would break it.
/// </summary>
internal static class TableOfContents
{
    private static readonly (string Folder, string Title)[] _sections =
    [
        ("conception", "Conception"),
        ("docs/features", "Fonctionnalités"),
        ("docs/architecture", "Architecture"),
        ("docs/reference", "Référence"),
        ("docs/guides", "Guides"),
        ("docs/decisions", "Décisions"),
        ("docs/getting-started", "Démarrer"),
    ];

    private static readonly Dictionary<string, string> _folderTitles = new(StringComparer.Ordinal)
    {
        ["decouverte"] = "Découverte",
        ["ux"] = "Interface et UX",
    };

    public static void Write(string work)
    {
        var bar = new StringBuilder("- name: Accueil\n  href: index.md\n");

        foreach ((string folder, string title) in _sections)
        {
            string path = Path.Combine(work, folder);
            bar.Append($"- name: {Quoted(title)}\n  href: {folder}/\n  topicHref: {folder}/{LandingPage(path)}\n");
            File.WriteAllText(Path.Combine(path, "toc.yml"), Entries(path, prefix: "", depth: 0));
        }

        File.WriteAllText(Path.Combine(work, "toc.yml"), bar.ToString());
    }

    private static string Entries(string folder, string prefix, int depth)
    {
        string margin = new(' ', depth * 4);
        string[] pages = [.. Directory.GetFiles(folder, "*.md")
            .Select(page => Path.GetFileNameWithoutExtension(page))
            .Where(name => name is not ("README" or "index"))
            .Order(StringComparer.Ordinal)];
        IEnumerable<string> folders = Directory.GetDirectories(folder)
            .Where(path => Directory.GetFiles(path, "*.md", SearchOption.AllDirectories).Length > 0)
            .Select(path => Path.GetFileName(path))
            .Except(pages, StringComparer.Ordinal)
            .Order(StringComparer.Ordinal);

        return string.Concat(
        [
            depth == 0 ? Entry(margin, "Présentation", LandingPage(folder)) : "",
            .. pages.Select(name => Entry(margin, Title(Path.Combine(folder, name + ".md")), $"{prefix}{name}.md")
                + Items(folder, name, prefix, depth)),
            .. folders.Select(name => FolderEntry(folder, name, prefix, margin) + Items(folder, name, prefix, depth)),
        ]);
    }

    private static string Items(string folder, string name, string prefix, int depth)
    {
        string path = Path.Combine(folder, name);
        string items = Directory.Exists(path) ? Entries(path, $"{prefix}{name}/", depth + 1) : "";
        return items.Length == 0 ? "" : $"{new string(' ', depth * 4)}  items:\n{items}";
    }

    private static string FolderEntry(string folder, string name, string prefix, string margin)
    {
        string landing = LandingPage(Path.Combine(folder, name));
        string page = Path.Combine(folder, name, landing);
        return File.Exists(page)
            ? Entry(margin, Title(page), $"{prefix}{name}/{landing}")
            : $"{margin}- name: {Quoted(_folderTitles.GetValueOrDefault(name, name))}\n";
    }

    private static string Entry(string margin, string title, string href) =>
        $"{margin}- name: {Quoted(title)}\n{margin}  href: {href}\n";

    private static string LandingPage(string folder) =>
        File.Exists(Path.Combine(folder, "README.md")) ? "README.md" : "index.md";

    private static string Title(string page) =>
        File.ReadLines(page).FirstOrDefault(line => line.StartsWith("# ", StringComparison.Ordinal))?[2..].Trim()
        ?? Path.GetFileNameWithoutExtension(page);

    private static string Quoted(string text) =>
        $"\"{text.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal)}\"";
}
