using System.Text.RegularExpressions;
using Haversack.Architecture.Tests.Fixtures;
using Shouldly;
using Xunit;

namespace Haversack.Architecture.Tests.Rules;

/// <summary>
/// A page under docs/ or conception/ is written in French, every other page in English, as AGENTS.md says. A block is
/// refused when the small words of the other language outnumber those of its own. The tool writes the index pages.
/// </summary>
public sealed class DocumentationLanguageTests
{
    private const int _fewestWords = 3;

    private static readonly string[] _skipped = ["plans", "code-templates", "_work", "_site"];

    private static readonly string[] _inFrench = ["docs/", "conception/"];

    private static readonly string[] _exempt = ["CHANGELOG.md", "index.md"];

    private static readonly Regex _fence = new(
        @"^[ \t]*(?<mark>```+|~~~+).*?^[ \t]*\k<mark>[ \t]*\r?$",
        RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture | RegexOptions.Multiline | RegexOptions.Singleline,
        TimeSpan.FromSeconds(5));

    private static readonly Regex _notProse = new(
        @"`[^`]*`|\]\([^)]*\)|<[^>\n]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(5));

    private static readonly Regex _block = new(
        @"\r?\n[ \t]*\r?\n|\r?\n(?=[ \t]*(?:\||[-*] |\d+\. |#))",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(5));

    private static readonly Regex _english = new(
        @"\b(?:the|of|and|is|are|to|that|with|for|which|by|it|its|this|from|not|a|in|an|as)\b",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase,
        TimeSpan.FromSeconds(5));

    private static readonly Regex _french = new(
        @"\b(?:le|la|les|des|du|de|un|une|et|est|sont|dans|pour|par|qui|que|ce|cette|sur|avec|pas|à|au|aux|en|ou|se|son|sa|ses|il|elle)\b|\b[ldnscj]['’]",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase,
        TimeSpan.FromSeconds(5));

    [Fact]
    public void EveryPage_IsWrittenInTheLanguageOfItsFolder()
    {
        (string Path, string Text)[] pages = [.. RepositoryTree.SourceFiles(ProjectReferenceGraph.RepositoryRoot, "*.md", _skipped)
            .Where(page => !_exempt.Contains(Path.GetFileName(page), StringComparer.Ordinal))
            .Select(page => (RepositoryTree.Relative(page), File.ReadAllText(page)))];

        pages.ShouldContain(page => page.Path == "docs/README.md", "the rule reads the repository and found no French page.");
        pages.ShouldContain(page => page.Path == "README.md", "the rule reads the repository and found no English page.");

        pages.SelectMany(page => Misplaced(page.Path, page.Text))
            .ShouldBeEmpty("docs/ and conception/ are in French, every other page in English: translate these, or quote them as code.");
    }

    [Fact]
    public void TheRule_RefusesTheOtherLanguage_AndLeavesCodeAlone()
    {
        const string french = "Cette page est dans la langue de la documentation.";
        const string english = "The page is in the language of the code.";

        Misplaced("docs/a.md", french).ShouldBeEmpty();
        Misplaced("README.md", english).ShouldBeEmpty();
        Misplaced("docs/a.md", $"{french}\n\n{english}\n").ShouldBe([$"docs/a.md: {english}"]);
        Misplaced("README.md", $"{english}\n\n{french}\n").ShouldBe([$"README.md: {french}"]);
        Misplaced("docs/a.md", $"Une commande :\n\n```bash\n# {english}\nls\n```\n").ShouldBeEmpty();
        Misplaced("docs/a.md", $"Le message est `{english}`.\n").ShouldBeEmpty();
        Misplaced("docs/a.md", "| Clé | Rôle |\n|---|---|\n| `Key` | The name of the file. |\n").ShouldHaveSingleItem();
    }

    private static IEnumerable<string> Misplaced(string path, string text)
    {
        bool inFrench = _inFrench.Any(folder => path.StartsWith(folder, StringComparison.Ordinal));
        (Regex own, Regex other) = inFrench ? (_french, _english) : (_english, _french);

        return _block.Split(_fence.Replace(text, "\n"))
            .Select(block => _notProse.Replace(block, " ").Trim())
            .Where(block => other.Count(block) is var foreign && foreign >= _fewestWords && foreign > own.Count(block))
            .Select(block => $"{path}: {block.Split('\n')[0].Trim()}");
    }
}
