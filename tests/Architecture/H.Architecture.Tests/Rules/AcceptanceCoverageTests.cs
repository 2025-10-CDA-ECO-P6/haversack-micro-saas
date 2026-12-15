using System.Text.RegularExpressions;
using Haversack.Architecture.Tests.Fixtures;
using Shouldly;
using Xunit;

namespace Haversack.Architecture.Tests.Rules;

/// <summary>
/// A feature states its rules in regles.md and proves them in acceptation.md. An RB rule comes from
/// a user story, so a scenario shows it; an R rule may constrain the design alone, and a scenario is optional.
/// </summary>
public sealed class AcceptanceCoverageTests
{
    private static readonly Regex _rule = new(
        @"^\| (?<id>R(?:B|-[A-Z]+)-\d+(?:-\d+[a-z]?)?) \|",
        RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture | RegexOptions.Multiline,
        TimeSpan.FromSeconds(1));

    private static readonly Regex _tag = new(
        @"@(?<id>R(?:B|-[A-Z]+)-\d+(?:-\d+[a-z]?)?)(?=\s|$)",
        RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture,
        TimeSpan.FromSeconds(1));

    [Fact]
    public void EveryRule_IsStatedOnce_AndEveryStoryRuleHasAScenario()
    {
        string features = Path.Combine(ProjectReferenceGraph.RepositoryRoot, "docs", "features");
        (string Page, string Text)[] pages = [.. RepositoryTree.SourceFiles(features, "*.md")
            .Select(file => (RepositoryTree.Relative(features, file), File.ReadAllText(file)))];

        (string Page, string Text)[] rules = [.. pages.Where(page => page.Page.EndsWith("/regles.md", StringComparison.Ordinal))];
        rules.ShouldNotBeEmpty("the rule reads docs/features/<feature>/regles.md and found none.");

        Problems(rules, [.. pages.Where(page => page.Page.EndsWith("/acceptation.md", StringComparison.Ordinal))])
            .ShouldBeEmpty("a rule is stated in one regles.md alone, and a scenario of acceptation.md carries the tag of each RB rule.");
    }

    [Fact]
    public void TheRule_RefusesEachDefect_AndAcceptsACoveredRule()
    {
        const string rules = "| RB-01-02a | A story rule. | US-01-01 | à coder |\n| R-LOC-01 | A design rule. | Domaine | à coder |\n";

        Problems([("a/regles.md", rules)], [("a/acceptation.md", "@US-01-01 @RB-01-02a\nScénario: ...\n")]).ShouldBeEmpty();

        Problems([("a/regles.md", rules)], []).ShouldBe(["a/regles.md: RB-01-02a has no scenario"]);
        Problems([("a/regles.md", rules)], [("a/acceptation.md", "@RB-01-02a @R-LOC-02\n")])
            .ShouldBe(["a/acceptation.md: @R-LOC-02 names no rule"]);
        Problems([("a/regles.md", rules), ("b/regles.md", rules)], [("a/acceptation.md", "@RB-01-02a\n")])
            .ShouldBe(["RB-01-02a is stated in a/regles.md, b/regles.md", "R-LOC-01 is stated in a/regles.md, b/regles.md"], ignoreOrder: true);
    }

    private static IEnumerable<string> Problems((string Page, string Text)[] rulePages, (string Page, string Text)[] scenarioPages)
    {
        ILookup<string, string> stated = Identifiers(rulePages, _rule);
        ILookup<string, string> tagged = Identifiers(scenarioPages, _tag);

        return
        [
            .. stated.Where(rule => rule.Count() > 1).Select(rule => $"{rule.Key} is stated in {string.Join(", ", rule)}"),
            .. stated.Where(rule => rule.Key.StartsWith("RB-", StringComparison.Ordinal) && !tagged.Contains(rule.Key))
                .Select(rule => $"{rule.First()}: {rule.Key} has no scenario"),
            .. tagged.Where(tag => !stated.Contains(tag.Key)).Select(tag => $"{tag.First()}: @{tag.Key} names no rule"),
        ];
    }

    private static ILookup<string, string> Identifiers((string Page, string Text)[] pages, Regex form) =>
        pages.SelectMany(page => form.Matches(page.Text).Select(match => (Id: match.Groups["id"].Value, page.Page)))
            .Distinct()
            .ToLookup(found => found.Id, found => found.Page, StringComparer.Ordinal);
}
