using System.Xml.Linq;
using Haversack.Architecture.Tests.Fixtures;
using Shouldly;
using Xunit;

namespace Haversack.Architecture.Tests.Rules;

public sealed class GlobalizationTests
{
    [Fact]
    public void TheCode_IsAnalysedAsInvariant_WhateverTheDatabase()
    {
        XDocument props = XDocument.Load(Path.Combine(ProjectReferenceGraph.RepositoryRoot, "Directory.Build.props"));

        props.Descendants("InvariantGlobalization").Select(property => property.Value.Trim()).ShouldBe(
            ["true"],
            "Directory.Build.props keeps InvariantGlobalization true, so the culture analyzers read every project as invariant; "
            + "a database whose client needs ICU turns on the runtime option alone, in Directory.Build.targets.");
    }

    [Fact]
    public void TheRuntime_LoadsIcuOnlyWhereTheDatabaseClientNeedsIt()
    {
        AppContext.TryGetSwitch("System.Globalization.Invariant", out bool invariant)
            .ShouldBeTrue("Every project's runtimeconfig.json carries the invariant globalization option.");

        invariant.ShouldBeTrue("Only SQL Server's client needs ICU, so no other database turns invariant mode off.");
    }
}
