using System.Globalization;
using System.Text.Json;
using Docfx;
using Docfx.Common;
using Haversack.DocsSite;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

string root = RepositoryRoot(Directory.GetCurrentDirectory());
string site = Path.Combine(root, "docs-site");
string configuration = Path.Combine(site, "docfx.json");
string work = Path.Combine(site, "_work");
string output = Path.Combine(site, "_site");

using JsonDocument json = JsonDocument.Parse(await File.ReadAllTextAsync(configuration));
string repositoryUrl = json.RootElement
    .GetProperty("build").GetProperty("globalMetadata").GetProperty("_repoUrl").GetString()!;

Empty(work);
Empty(output);

int rewritten = new WorkingCopy(root, work, repositoryUrl).Write();
Console.WriteLine($"{rewritten} links rewritten");
TableOfContents.Write(work);

await Docset.Build(configuration);
int reported = Logger.WarningCount + Logger.ErrorCount;
if (reported > 0)
{
    await Console.Error.WriteLineAsync($"DocFX reported {reported} warnings or errors.");
    return 1;
}

foreach (string readme in Directory.GetFiles(output, "README.html", SearchOption.AllDirectories))
{
    string index = Path.Combine(Path.GetDirectoryName(readme)!, "index.html");
    if (!File.Exists(index))
        File.Copy(readme, index);
}

if (BuiltSite.CountBrokenLinks(output) > 0)
    return 1;

if (args.Contains("--serve"))
    await PreviewServer.RunAsync(output, 8080);

return 0;

static void Empty(string folder)
{
    if (Directory.Exists(folder))
        Directory.Delete(folder, recursive: true);
}

static string RepositoryRoot(string start)
{
    DirectoryInfo? folder = new(start);
    while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "cleanarch.json")))
        folder = folder.Parent;

    return folder?.FullName ?? throw new InvalidOperationException("Run the site from inside the repository.");
}
