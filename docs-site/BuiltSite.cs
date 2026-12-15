using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace Haversack.DocsSite;

/// <summary>Reads the links and the anchors of the built pages, which DocFX does not check.</summary>
internal static class BuiltSite
{
    public static int CountBrokenLinks(string root)
    {
        var parser = new HtmlParser();
        var pages = Directory.EnumerateFiles(root, "*.html", SearchOption.AllDirectories)
            .ToDictionary(file => file, file => (IDocument)parser.ParseDocument(File.ReadAllText(file)), StringComparer.Ordinal);
        var anchors = pages.ToDictionary(page => page.Key, page => AnchorsOf(page.Value), StringComparer.Ordinal);

        int links = 0;
        int broken = 0;
        foreach ((string page, IDocument document) in pages.OrderBy(page => page.Key, StringComparer.Ordinal))
        {
            foreach (string target in InternalTargets(document))
            {
                links++;
                if (Resolves(page, target, anchors))
                    continue;

                broken++;
                Console.Error.WriteLine($"broken link: {Path.GetRelativePath(root, page)} -> {target}");
            }
        }

        Console.WriteLine($"{pages.Count} pages, {links} internal links, {broken} broken");
        return broken;
    }

    private static HashSet<string> AnchorsOf(IDocument document) =>
    [
        .. document.QuerySelectorAll("[id]").Select(element => element.Id!),
        .. document.QuerySelectorAll("a[name]").Select(element => element.GetAttribute("name")!),
    ];

    private static IEnumerable<string> InternalTargets(IDocument document) =>
        document.QuerySelectorAll("a[href], link[href], script[src], img[src]")
            .Select(element => element.GetAttribute("href") ?? element.GetAttribute("src")!)
            .Where(target => target.Length > 0
                && !target.StartsWith("//", StringComparison.Ordinal)
                && !(Uri.TryCreate(target, UriKind.Absolute, out Uri? uri) && !uri.IsFile));

    private static bool Resolves(string page, string target, Dictionary<string, HashSet<string>> anchors)
    {
        string[] parts = target.Split('#', 2);
        string path = Uri.UnescapeDataString(parts[0].Split('?')[0]);
        string file = path.Length == 0 ? page : Path.GetFullPath(Path.Combine(Path.GetDirectoryName(page)!, path));
        if (Directory.Exists(file))
            file = Path.Combine(file, "index.html");

        if (!File.Exists(file))
            return false;

        string anchor = parts.Length == 2 ? Uri.UnescapeDataString(parts[1]) : "";
        return anchor is "" or "top" || (anchors.TryGetValue(file, out HashSet<string>? known) && known.Contains(anchor));
    }
}
