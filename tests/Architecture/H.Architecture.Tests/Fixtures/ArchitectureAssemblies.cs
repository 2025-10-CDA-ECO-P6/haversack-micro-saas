using System.Reflection;
using Haversack.Application;
using Haversack.Application.Auth;
using Haversack.Application.Core;
using Haversack.Domain.Common.Tagging;
using Haversack.Domain.Core.Common.Primitives;
using Haversack.Infrastructure.Auth;
using Haversack.Infrastructure.Email;
using Haversack.Infrastructure.InMemory;
using Haversack.Infrastructure.Persistence;
using Haversack.Presentation.Core;

namespace Haversack.Architecture.Tests.Fixtures;

internal static class ArchitectureAssemblies
{
    internal const string DomainNamespace = "Haversack.Domain";
    internal const string DomainCoreNamespace = "Haversack.Domain.Core";
    internal const string ApplicationNamespace = "Haversack.Application";
    internal const string ApplicationCoreNamespace = "Haversack.Application.Core";
    internal const string ApplicationAuthNamespace = "Haversack.Application.Auth";
    internal const string InfrastructureNamespace = "Haversack.Infrastructure";
    internal const string PresentationNamespace = "Haversack.Api";
    internal const string PresentationCoreNamespace = "Haversack.Presentation.Core";

    internal const string PersistenceNamespace = "Haversack.Infrastructure.Persistence";
    internal const string IdentityInfrastructureNamespace = "Haversack.Infrastructure.Auth";
    internal const string EmailInfrastructureNamespace = "Haversack.Infrastructure.Email";
    internal const string InMemoryInfrastructureNamespace = "Haversack.Infrastructure.InMemory";

    internal const string PersistenceCommonNamespace = "Haversack.Infrastructure.Persistence.Common";

    internal const string PersistenceFeaturesNamespace = "Haversack.Infrastructure.Persistence.Features";

    internal const string DomainFeaturesNamespace = "Haversack.Domain.Features";

    internal const string ApplicationFeaturesNamespace = "Haversack.Application.Features";

    private static readonly Lazy<Assembly> _domain = new(() => Anchor(typeof(Tag), DomainNamespace));

    private static readonly Lazy<Assembly> _domainCore =
        new(() => Anchor(typeof(IAggregateRoot), DomainCoreNamespace));

    private static readonly Lazy<Assembly> _application =
        new(() => Anchor(typeof(ApplicationModule), ApplicationNamespace));

    private static readonly Lazy<Assembly> _applicationCore =
        new(() => Anchor(typeof(ApplicationCoreModule), ApplicationCoreNamespace));

    private static readonly Lazy<Assembly> _applicationAuth =
        new(() => Anchor(typeof(ApplicationAuthModule), ApplicationAuthNamespace));

    private static readonly Lazy<Assembly> _presentationCore =
        new(() => Anchor(typeof(PresentationCoreModule), PresentationCoreNamespace));

    private static readonly Lazy<Assembly> _persistence =
        new(() => Anchor(typeof(PersistenceModule), PersistenceNamespace));

    private static readonly Lazy<Assembly> _identityInfrastructure =
        new(() => Anchor(typeof(AuthModule), IdentityInfrastructureNamespace));

    private static readonly Lazy<Assembly> _emailInfrastructure =
        new(() => Anchor(typeof(EmailModule), EmailInfrastructureNamespace));

    private static readonly Lazy<Assembly> _inMemoryInfrastructure =
        new(() => Anchor(typeof(InMemoryModule), InMemoryInfrastructureNamespace));

    private static readonly Lazy<IReadOnlyList<Assembly>> _allInfrastructure =
        new(() => LayerAssemblies("Infrastructure"));

    private static readonly Lazy<IReadOnlyList<Assembly>> _modulesBesidesPersistence =
        new(() => LayerAssemblies("Infrastructure", project =>
            ProjectReferenceGraph.IsInfrastructureModule(project.Name)
            && !string.Equals(project.Name, PersistenceNamespace, StringComparison.Ordinal)));

    private static readonly Lazy<IReadOnlyList<Assembly>> _productionInfrastructure =
        new(() => LayerAssemblies("Infrastructure", module => ProjectReferenceGraph.Hosts
            .Any(host => host.References.Contains(module.Name))));

    private static readonly Lazy<IReadOnlyList<Assembly>> _applicationLayer =
        new(() => LayerAssemblies("Application"));

    private static readonly Lazy<IReadOnlyList<Assembly>> _domainLayer =
        new(() => LayerAssemblies("Domain"));

    private static readonly Lazy<IReadOnlyList<Assembly>> _presentationLayer =
        new(() => LayerAssemblies("Presentation", project =>
            ProjectReferenceGraph.ArchitectureTestReferences.Contains(project.Name)));

    internal static Assembly Domain => _domain.Value;

    internal static Assembly DomainCore => _domainCore.Value;

    internal static Assembly Application => _application.Value;

    internal static Assembly ApplicationCore => _applicationCore.Value;

    internal static Assembly ApplicationAuth => _applicationAuth.Value;

    internal static Assembly PresentationCore => _presentationCore.Value;

    internal static Assembly Persistence => _persistence.Value;

    internal static Assembly IdentityInfrastructure => _identityInfrastructure.Value;

    internal static Assembly EmailInfrastructure => _emailInfrastructure.Value;

    internal static Assembly InMemoryInfrastructure => _inMemoryInfrastructure.Value;

    internal static IReadOnlyList<Assembly> ModulesBesidesPersistence => _modulesBesidesPersistence.Value;

    internal static IReadOnlyList<Assembly> ProductionInfrastructure => _productionInfrastructure.Value;

    internal static IReadOnlyList<Assembly> AllInfrastructure => _allInfrastructure.Value;

    internal static IReadOnlyList<Assembly> ApplicationLayer => _applicationLayer.Value;

    internal static IReadOnlyList<Assembly> DomainLayer => _domainLayer.Value;

    internal static IReadOnlyList<Assembly> PresentationLayer => _presentationLayer.Value;

    internal static string NamespaceOf(Assembly assembly) =>
        assembly.GetName().Name
        ?? throw new InvalidOperationException("A product assembly has no simple name.");

    private static IReadOnlyList<Assembly> LayerAssemblies(
        string layerFolder,
        Func<ProjectNode, bool>? keep = null)
    {
        var projects = ProjectReferenceGraph
            .ProjectsInLayer(layerFolder)
            .Where(keep ?? (_ => true))
            .ToList();

        if (projects.Count == 0)
        {
            throw new InvalidOperationException(
                $"The project graph reports no project under 'src\\{layerFolder}' for this set. " +
                "Every rule written over it would pass by reading nothing.");
        }

        return [.. projects.Select(project => Load(project.Name))];
    }

    internal static void RequireDirectReference(string projectName, IReadOnlySet<string> referenced)
    {
        if (referenced.Contains(projectName))
        {
            return;
        }

        string testProject = ProjectReferenceGraph.ArchitectureTestProjectFile;
        string include = ProjectReferenceGraph.SourceProjects.TryGetValue(projectName, out var project)
            ? Path.GetRelativePath(
                Path.GetDirectoryName(testProject)!,
                Path.Combine(ProjectReferenceGraph.RepositoryRoot, project.RelativePath))
            : projectName + ".csproj";

        throw new InvalidOperationException(
            $"'{projectName}' is not referenced by the architecture test project itself, so the rules aimed " +
            "at it run only while another reference happens to bring it along, and stop with a load error once that " +
            $"reference goes. Add <ProjectReference Include=\"{include}\" /> to " +
            $"'{Path.GetRelativePath(ProjectReferenceGraph.RepositoryRoot, testProject)}'.");
    }

    private static Assembly Load(string assemblyName)
    {
        RequireDirectReference(assemblyName, ProjectReferenceGraph.ArchitectureTestReferences);

        try
        {
            return Assembly.Load(new AssemblyName(assemblyName));
        }
        catch (Exception exception) when (exception is FileNotFoundException or BadImageFormatException)
        {
            throw new InvalidOperationException(
                $"'{assemblyName}' exists under src but could not be loaded by name. " +
                "Haversack.Architecture.Tests has to reference every project it addresses, or the " +
                "rules aimed at this one check nothing.",
                exception);
        }
    }

    private static Assembly Anchor(Type anchor, string expectedAssemblyName)
    {
        RequireDirectReference(expectedAssemblyName, ProjectReferenceGraph.ArchitectureTestReferences);

        var assembly = anchor.Assembly;
        string? actualName = assembly.GetName().Name;

        if (!string.Equals(actualName, expectedAssemblyName, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"Expected '{anchor.FullName}' to live in assembly '{expectedAssemblyName}' but it " +
                "lives in '" + actualName + "'. The architecture rules address assemblies and " +
                "namespaces by name; fix the anchor before trusting them.");
        }

        var loaded = Assembly.Load(new AssemblyName(expectedAssemblyName));

        if (!ReferenceEquals(loaded, assembly))
        {
            throw new InvalidOperationException(
                $"'{expectedAssemblyName}' resolved to two different assembly instances.");
        }

        return assembly;
    }
}
