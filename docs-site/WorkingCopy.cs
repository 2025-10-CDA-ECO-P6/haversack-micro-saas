using System.Text.RegularExpressions;

namespace Haversack.DocsSite;

/// <summary>
/// The copy DocFX builds. The pages are written for GitHub, where a link to a folder or to a source
/// file works and DocFX reports it: such a link is rewritten in the copy, never in the page.
/// </summary>
internal sealed partial class WorkingCopy(string root, string destination, string repositoryUrl)
{
    private const string _branch = "main";

    private static readonly string[] _published = ["docs", "conception"];

    private static readonly string[] _unpublished = ["docs/plans/", "docs/_page-templates/", "docs/reference/dossier-projet/rgpd/public/", "conception/decouverte/entretiens/comptes-rendus/"];

    private int _rewritten;

    public int Write()
    {
        CopyMarkdown("README.md", "index.md");

        foreach (string file in _published
            .SelectMany(folder => Directory.EnumerateFiles(Path.Combine(root, folder), "*", SearchOption.AllDirectories))
            .Select(file => Relative(file))
            .Where(IsPublished))
        {
            switch (Path.GetExtension(file))
            {
                case ".md":
                    CopyMarkdown(file, file);
                    break;
                case ".html":
                    WriteCopy(file, HtmlLinkToMarkdown().Replace(Read(file), "$1.html$2"));
                    break;
                default:
                    Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(destination, file))!);
                    File.Copy(Path.Combine(root, file), Path.Combine(destination, file));
                    break;
            }
        }

        return _rewritten;
    }

    private static bool IsPublished(string file) =>
        !Array.Exists(_unpublished, folder => file.StartsWith(folder, StringComparison.Ordinal));

    private void CopyMarkdown(string source, string target)
    {
        string folder = Path.GetDirectoryName(Path.Combine(root, source))!;
        bool inCode = false;
        var lines = new List<string>();

        foreach (string line in Read(source).Split('\n'))
        {
            if (line.TrimStart().StartsWith("```", StringComparison.Ordinal))
                inCode = !inCode;

            lines.Add(inCode ? line : MarkdownLink().Replace(line, link => Rewrite(link, folder)));
        }

        WriteCopy(target, string.Join('\n', lines));
    }

    private string Rewrite(Match link, string folder)
    {
        string target = link.Groups["path"].Value;
        if (AbsoluteTarget().IsMatch(target))
            return link.Value;

        string path = Path.GetFullPath(Path.Combine(folder, Uri.UnescapeDataString(target)));
        string relative = Relative(path);
        bool published = IsPublished(relative)
            && Array.Exists(_published, name => relative == name || relative.StartsWith(name + "/", StringComparison.Ordinal));

        string? replacement = null;
        if (Directory.Exists(path))
        {
            string? page = published
                ? Array.Find(["README.md", "index.md"], name => File.Exists(Path.Combine(path, name)))
                : null;
            replacement = page is null ? OnGitHub("tree", relative) : $"{target.TrimEnd('/')}/{page}";
        }
        else if (File.Exists(path) && !published)
        {
            replacement = OnGitHub("blob", relative);
        }

        if (replacement is null)
            return link.Value;

        _rewritten++;
        return $"]({replacement}{link.Groups["anchor"].Value})";
    }

    private string OnGitHub(string kind, string relative) =>
        $"{repositoryUrl.TrimEnd('/')}/{kind}/{_branch}/{relative}";

    private string Read(string file) => File.ReadAllText(Path.Combine(root, file));

    private string Relative(string path) => Path.GetRelativePath(root, path).Replace('\\', '/');

    private void WriteCopy(string file, string text)
    {
        string path = Path.Combine(destination, file);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    [GeneratedRegex(@"\]\((?<path>[^)\s#]+)(?<anchor>#[^)\s]*)?\)", RegexOptions.CultureInvariant)]
    private static partial Regex MarkdownLink();

    [GeneratedRegex("(href=\"(?![a-z]+:)[^\"#]+)\\.md([#\"])", RegexOptions.CultureInvariant)]
    private static partial Regex HtmlLinkToMarkdown();

    [GeneratedRegex("^([a-z][a-z0-9+.-]*:|/)", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
    private static partial Regex AbsoluteTarget();
}
