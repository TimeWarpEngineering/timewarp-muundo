#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo-pele/timewarp-muundo-pele.csproj
#:project $(SourceDirectory)timewarp-muundo-conformance/timewarp-muundo-conformance.csproj
#:property JsonSerializerIsReflectionEnabledByDefault=true
#:property DynamicCodeSupport=true

#region Purpose
// SolutionConformance.Check against a fixture that crosses a forbidden edge, the same fixture read from a
// project and from a directory with no solution, a solution that leaves a project out, and this repository.
#endregion
#region Design
// A block namespace, not a file-scoped one: the runfile's top-level return has to sit above the
// namespace, and a file-scoped namespace cannot follow other members. The fixture sets AssemblyName
// to App and Lib so a match on the project file stem would miss the package and report no violation.
#endregion

using TimeWarp.Muundo.Conformance;
using TimeWarp.Muundo.Pele;
using TimeWarp.Pele.Diagrams.Package;
using TimeWarp.Ramani.Packages;

#if !JARIBU_MULTI
return await TimeWarp.Jaribu.TestRunner.RunAllTests();
#endif

namespace SolutionConformance_
{

[TestTag("Conformance")]
[Timeout(600000)]
public class Check_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<Check_Given_>();

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task RefusedEdge_Should_NamePackageRuleFileAndLine()
  {
    string fixture = Fixture("refused");
    ConformanceCheckResult result = SolutionConformance.Check(RefusedModel(), Path.Combine(fixture, "refused.slnx"));

    int projectLine = LineOf(fixture, "app/app.csproj", "ProjectReference Include=\"../lib/lib.csproj\"");
    int typeLine = LineOf(fixture, "app/app.cs", "Lib.LibType");
    string expected = string.Join
    (
      '\n',
      [
        $"App -> Lib refused by PK010 at app/app.csproj:{projectLine}",
        $"App -> Lib refused by PK010 at app/app.cs:{typeLine}"
      ]
    );

    result.Violations.Count.ShouldBe(2);
    result.Violations[0].FromPackage.ShouldBe("App");
    result.Violations[0].ToPackage.ShouldBe("Lib");
    result.Violations[0].RuleId.ShouldBe("PK010");
    result.Violations[0].Evidence.File.ShouldBe("app/app.csproj");
    result.Violations[1].Evidence.File.ShouldBe("app/app.cs");
    result.Errors.Count.ShouldBe(2);
    result.Violations[0].ObservedPair.ShouldBe(new ObservedNamePair("app", "lib"));
    result.NamespaceReadResult.Graph.Edges.ShouldContain(result.Violations[1].ObservedEdge);
    PackageDiagram packageDiagram = ObservedPackageDiagram.ToDiagram
    (
      result.SolutionReadResult.Graph,
      result.Violations.Select(conformanceViolation => conformanceViolation.ObservedPair)
    );
    packageDiagram.Edges.ShouldHaveSingleItem().PackageEdgeStatus.ShouldBe(PackageEdgeStatus.Violation);
    result.UnclaimedNames.ShouldBeEmpty();
    result.MissingProjects.ShouldBeEmpty();
    result.ProjectFailures.ShouldBeEmpty();
    result.UnresolvedReferences.ShouldBeEmpty();
    result.HasErrors.ShouldBeTrue();
    result.FailureMessage.ShouldBe(expected);
    InvalidOperationException exception = Should.Throw<InvalidOperationException>(() => result.ThrowIfFailed());
    exception.Message.ShouldBe(expected);
    ConformanceCheckResult projectOnlyConformanceCheckResult = SolutionConformance.Check(RefusedModel(), Path.Combine(fixture, "refused.slnx"), new() { ProjectOnly = true });
    projectOnlyConformanceCheckResult.Violations.ShouldHaveSingleItem().ObservedEdge.ShouldBe(result.Violations[0].ObservedEdge);
    projectOnlyConformanceCheckResult.NamespaceReadResult.Graph.Nodes.ShouldBeEmpty();
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task AllowedDependency_Should_Pass()
  {
    string fixture = Fixture("refused");
    ConformanceCheckResult result = SolutionConformance.Check(AllowedModel(), Path.Combine(fixture, "refused.slnx"));

    result.Violations.ShouldBeEmpty();
    result.UnclaimedNames.ShouldBeEmpty();
    result.ProjectFailures.ShouldBeEmpty();
    result.UnresolvedReferences.ShouldBeEmpty();
    result.HasErrors.ShouldBeFalse();
    result.FailureMessage.ShouldBeEmpty();
    result.ThrowIfFailed();
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task UnclaimedName_Should_WarnUnlessTheOptionSaysError()
  {
    string fixture = Fixture("refused");
    string solution = Path.Combine(fixture, "refused.slnx");
    ConformanceCheckResult warning = SolutionConformance.Check(AppOnlyModel(), solution);

    warning.Violations.ShouldBeEmpty();
    warning.HasErrors.ShouldBeFalse();
    warning.FailureMessage.ShouldBeEmpty();
    warning.ThrowIfFailed();
    UnclaimedNameFinding lib = warning.UnclaimedNames.ShouldHaveSingleItem();
    lib.Name.ShouldBe("Lib");
    lib.IsError.ShouldBeFalse();
    lib.Evidence.ShouldNotBeNull();
    lib.Evidence.Value.File.ShouldBe("app/app.csproj");

    ConformanceCheckResult error = SolutionConformance.Check
    (
      AppOnlyModel(),
      solution,
      new ConformanceCheckOptions { UnclaimedNamesAreErrors = true }
    );

    error.HasErrors.ShouldBeTrue();
    error.FailureMessage.ShouldContain("Unclaimed name 'Lib' at app/app.csproj:");
    error.UnclaimedNames.ShouldHaveSingleItem().IsError.ShouldBeTrue();
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task ThisRepository_Should_MatchItsPackageModel()
  {
    ConformanceCheckResult result = SolutionConformance.Check(MuundoModel(), RepoRoot());

    result.Violations.ShouldBeEmpty();
    result.MissingProjects.ShouldBeEmpty();
    result.ProjectFailures.ShouldBeEmpty();
    result.UnresolvedReferences.ShouldBeEmpty();
    result.HasErrors.ShouldBeFalse();
    result.FailureMessage.ShouldBeEmpty();
    string[] unclaimed = result.UnclaimedNames.Select(finding => finding.Name).ToArray();
    unclaimed.ShouldContain("TimeWarp.SourceGenerators");
    unclaimed.ShouldNotContain("TimeWarp.Muundo");
    unclaimed.ShouldNotContain("TimeWarp.Muundo.Roslyn");
    unclaimed.ShouldNotContain("TimeWarp.Muundo.Conformance");
    unclaimed.ShouldNotContain("TimeWarp.Ramani.Packages");
    result.UnclaimedNames.ShouldAllBe(finding => finding.IsError == false);
    result.UnlistedProjects.ShouldAllBe(finding => finding.IsError == false);
    result.UnlistedProjects.Select(finding => finding.Path).ShouldContain("tests/timewarp-muundo-conformance-tests/fixtures/refused/app/app.csproj");
    result.ThrowIfFailed();
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task SourcePackageNamespace_Should_RequireAMerge()
  {
    string solution = Path.Combine(Fixture("source-package"), "source-package.slnx");
    ConformanceCheckResult depends = SolutionConformance.Check(SourcePackageDependsModel(), solution);

    depends.ProjectFailures.ShouldBeEmpty();
    depends.UnresolvedReferences.ShouldBeEmpty();
    depends.HasErrors.ShouldBeTrue();
    depends.Violations.ShouldNotBeEmpty();
    depends.Violations.ShouldAllBe(violation => violation.RuleId == "PK011");
    depends.Violations.ShouldAllBe(violation => violation.FromPackage == "Consumer" && violation.ToPackage == "FromPackage");
    depends.FailureMessage.ShouldContain("Consumer -> FromPackage refused by PK011");

    ConformanceCheckResult merged = SolutionConformance.Check(SourcePackageMergeModel(), solution);

    merged.Violations.ShouldBeEmpty();
    merged.UnclaimedNames.ShouldBeEmpty();
    merged.ProjectFailures.ShouldBeEmpty();
    merged.UnresolvedReferences.ShouldBeEmpty();
    merged.HasErrors.ShouldBeFalse();
    merged.FailureMessage.ShouldBeEmpty();
    merged.ThrowIfFailed();
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task MissingProject_Should_FailTheCheck()
  {
    string fixture = Fixture("missing");
    ConformanceCheckResult result = SolutionConformance.Check(AppOnlyModel(), Path.Combine(fixture, "missing.slnx"));

    int line = LineOf(fixture, "missing.slnx", "gone/gone.csproj");
    result.MissingProjects.ShouldHaveSingleItem().Path.ShouldBe("gone/gone.csproj");
    result.ProjectFailures.ShouldHaveSingleItem().Project.ShouldBe("gone");
    result.HasErrors.ShouldBeTrue();
    result.FailureMessage.ShouldContain($"Missing project 'gone/gone.csproj' at missing.slnx:{line}");
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task FailedProject_Should_FailTheCheck()
  {
    string fixture = Fixture("failed");
    ConformanceCheckResult result = SolutionConformance.Check(AppOnlyModel(), Path.Combine(fixture, "failed.slnx"));

    result.MissingProjects.ShouldBeEmpty();
    result.ProjectFailures.ShouldNotBeEmpty();
    result.HasErrors.ShouldBeTrue();
    result.FailureMessage.ShouldContain("Project 'bad' at bad/bad.csproj failed");
    ConformanceCheckResult projectOnlyConformanceCheckResult = SolutionConformance.Check(AppOnlyModel(), Path.Combine(fixture, "failed.slnx"), new() { ProjectOnly = true });
    projectOnlyConformanceCheckResult.HasErrors.ShouldBeFalse();
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task UnresolvedAssemblyNameAndProjectReference_Should_FailAndLeaveThePackageIncludeAsAWarning()
  {
    string fixture = Fixture("unresolved");
    ConformanceCheckResult result = SolutionConformance.Check(AppAndLibModel(), Path.Combine(fixture, "unresolved.slnx"));

    int line = LineOf(fixture, "app/app.csproj", "Include=\"$(DevToolsProject)\"");
    result.Violations.ShouldBeEmpty();
    result.ProjectFailures.ShouldBeEmpty();
    result.UnclaimedNames.ShouldBeEmpty();
    result.HasErrors.ShouldBeTrue();
    int assemblyLine = LineOf(fixture, "app/app.csproj", "<AssemblyName>");
    result.UnresolvedReferences.Single(reference => reference.Kind == UnresolvedReferenceKind.AssemblyName)
      .Include.ShouldBe("$(AppName)");
    result.FailureMessage.ShouldBe($"Unresolved assembly name '$(AppName)' at app/app.csproj:{assemblyLine}\nUnresolved project reference '$(DevToolsProject)' at app/app.csproj:{line}");
    UnresolvedReference package = result.UnresolvedReferences.Single
    (
      reference => reference.Kind == UnresolvedReferenceKind.Package
    );
    package.Include.ShouldBe("$(MuundoUnresolvedFixturePackageId)");
    result.FailureMessage.ShouldNotContain("MuundoUnresolvedFixturePackageId");
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task ConditionalAssemblyName_Should_UseTheProjectFileName()
  {
    string fixture = Fixture("conditional");
    ConformanceCheckResult result = SolutionConformance.Check(StemAndLibModel(), Path.Combine(fixture, "conditional.slnx"));

    result.ProjectFailures.ShouldBeEmpty();
    result.UnresolvedReferences.ShouldBeEmpty();
    result.UnclaimedNames.ShouldBeEmpty();
    ConformanceViolation violation = result.Violations.ShouldHaveSingleItem();
    violation.FromPackage.ShouldBe("App");
    violation.ToPackage.ShouldBe("Lib");
    violation.RuleId.ShouldBe("PK010");
    result.FailureMessage.ShouldNotContain("FromTarget");
    result.FailureMessage.ShouldNotContain("FromWhen");
    result.FailureMessage.ShouldNotContain("FromOtherwise");
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task Project_Should_CheckItAndTheProjectsItReaches()
  {
    string fixture = Fixture("no-solution");
    ConformanceCheckResult result = SolutionConformance.Check(RefusedModel(), Path.Combine(fixture, "app", "app.csproj"));

    int projectLine = LineOf(fixture, "app/app.csproj", "ProjectReference Include=\"../lib/lib.csproj\"");
    int typeLine = LineOf(fixture, "app/app.cs", "Lib.LibType");
    result.Violations.Count.ShouldBe(2);
    result.Violations[0].Message.ShouldBe($"App -> Lib refused by PK010 at app/app.csproj:{projectLine}");
    result.Violations[1].Message.ShouldBe($"App -> Lib refused by PK010 at app/app.cs:{typeLine}");
    result.UnclaimedNames.ShouldBeEmpty();
    result.MissingProjects.ShouldBeEmpty();
    result.ProjectFailures.ShouldBeEmpty();
    result.UnlistedProjects.ShouldBeEmpty();
    result.HasErrors.ShouldBeTrue();
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task DirectoryWithNoSolution_Should_CheckEveryProjectUnderIt()
  {
    string fixture = Fixture("no-solution");
    ConformanceCheckResult result = SolutionConformance.Check(AllowedModel(), fixture);

    result.Violations.ShouldBeEmpty();
    result.MissingProjects.ShouldBeEmpty();
    result.ProjectFailures.ShouldBeEmpty();
    result.UnresolvedReferences.ShouldBeEmpty();
    result.UnlistedProjects.ShouldBeEmpty();
    result.UnclaimedNames.Select(finding => finding.Name).ShouldContain("Other");
    result.UnclaimedNames.ShouldAllBe(finding => finding.IsError == false);
    result.HasErrors.ShouldBeFalse();

    ConformanceCheckResult refused = SolutionConformance.Check(RefusedModel(), fixture);
    refused.Violations.Count.ShouldBe(2);
    refused.Violations.ShouldAllBe(violation => violation.FromPackage == "App" && violation.ToPackage == "Lib");
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task UnlistedProject_Should_WarnUnlessTheOptionSaysError()
  {
    string solution = Path.Combine(Fixture("unlisted"), "unlisted.slnx");
    ConformanceCheckResult warning = SolutionConformance.Check(AllowedModel(), solution);

    warning.Violations.ShouldBeEmpty();
    warning.UnclaimedNames.ShouldBeEmpty();
    warning.ProjectFailures.ShouldBeEmpty();
    UnlistedProjectFinding extra = warning.UnlistedProjects.ShouldHaveSingleItem();
    extra.Path.ShouldBe("extra/extra.csproj");
    extra.SolutionFile.ShouldBe("unlisted.slnx");
    extra.IsError.ShouldBeFalse();
    warning.HasErrors.ShouldBeFalse();
    warning.FailureMessage.ShouldBeEmpty();

    ConformanceCheckResult error = SolutionConformance.Check
    (
      AllowedModel(),
      solution,
      new ConformanceCheckOptions { UnlistedProjectsAreErrors = true }
    );

    error.UnlistedProjects.ShouldHaveSingleItem().IsError.ShouldBeTrue();
    error.HasErrors.ShouldBeTrue();
    error.FailureMessage.ShouldBe("Unlisted project 'extra/extra.csproj' is not in unlisted.slnx");
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task PropertyDirectory_Should_FailForProjectInputButPassWithListedTarget()
  {
    string fixture = Fixture("outside");
    string app = Path.Combine(fixture, "app", "app.csproj");
    ConformanceCheckResult result = SolutionConformance.Check(AllowedModel(), app);
    AssertUnjudged(result, "app", "lib", "app.csproj", LineOf(fixture, "app/app.csproj", "$(LibraryRoot)"));

    ConformanceCheckResult listed = SolutionConformance.Check(AllowedModel(), Path.Combine(fixture, "listed.slnx"));
    listed.UnresolvedProjectEdges.ShouldBeEmpty();
    listed.FailureMessage.ShouldBeEmpty();
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task UnlistedTarget_Should_FailEvenWhenUnlistedProjectsAreWarnings()
  {
    string fixture = Fixture("outside");
    string solution = Path.Combine(fixture, "outside.slnx");
    ConformanceCheckResult result = SolutionConformance.Check(AllowedModel(), solution);
    result.UnlistedProjects.Single(item => item.Path == "lib/lib.csproj").IsError.ShouldBeFalse();
    AssertUnjudged(result, "app", "lib", "app/app.csproj", LineOf(fixture, "app/app.csproj", "$(LibraryRoot)"));

    result.NamespaceReadResult.ProjectsOutsideSet.ShouldHaveSingleItem().ShouldBe("lib/lib.csproj");
    result.NamespaceReadResult.Graph.Edges.ShouldContain(observedEdge => observedEdge.From == "App" && observedEdge.To == "Lib");
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task LiteralReference_Should_FailWhenOnlyTheFileNameMatchesAListedProject()
  {
    string fixture = Fixture("outside");
    ConformanceCheckResult result = SolutionConformance.Check(AllowedModel(), Path.Combine(fixture, "literal.slnx"));
    const string file = "literal/literal.csproj";
    AssertUnjudged(result, "literal", "lib", file, LineOf(fixture, file, "../other/lib.csproj"));
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task MissingTarget_Should_FailAtTheReferenceEvenWithoutASolutionEntry()
  {
    string fixture = Fixture("outside");
    ConformanceCheckResult result = SolutionConformance.Check(AppOnlyModel(), Path.Combine(fixture, "missing.slnx"));
    result.MissingProjects.ShouldBeEmpty();
    AssertUnjudged(result, "missing", "gone", "missing/missing.csproj", LineOf(fixture, "missing/missing.csproj", "gone.csproj"));
    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task BoundFileName_Should_NeverStandInForAnOutsideAssembly()
  {
    string fixture = Fixture("outside");
    PackageModelDefinition model = PackageModel.Named("Fixture")
      .Package("App").BoundTo("App").Done()
      .Package("Other").BoundTo("lib").Done()
      .Build();
    ConformanceCheckResult result = SolutionConformance.Check(model, Path.Combine(fixture, "outside.slnx"));
    result.Violations.ShouldBeEmpty();
    AssertUnjudged(result, "app", "lib", "app/app.csproj", LineOf(fixture, "app/app.csproj", "$(LibraryRoot)"));
    await Task.CompletedTask;
  }

  private static void AssertUnjudged(ConformanceCheckResult result, string from, string to, string file, int line)
  {
    result.HasErrors.ShouldBeTrue();
    ObservedEdge edge = result.UnresolvedProjectEdges.ShouldHaveSingleItem();
    edge.From.ShouldBe(from);
    edge.To.ShouldBe(to);
    edge.Evidence.ShouldBe(new GraphEvidence(file, line));
    result.FailureMessage.ShouldContain($"{from} -> {to} at {file}:{line}");
    result.UnclaimedNames.ShouldNotContain(item => item.Name == to);
  }

  private static PackageModelDefinition RefusedModel()
  {
    return PackageModel.Named("Fixture")
      .Package("App").BoundTo("App").Done()
      .Package("Lib").BoundTo("Lib").Done()
      .Build();
  }

  private static PackageModelDefinition AllowedModel()
  {
    return PackageModel.Named("Fixture")
      .Package("App").BoundTo("App").Done()
      .Package("Lib").BoundTo("Lib").Done()
      .Depends("App", "Lib")
      .Build();
  }

  private static PackageModelDefinition AppOnlyModel()
  {
    return PackageModel.Named("Fixture")
      .Package("App").BoundTo("App").Done()
      .Build();
  }

  private static PackageModelDefinition AppAndLibModel()
  {
    return PackageModel.Named("Fixture")
      .Package("App").BoundTo("App").Done()
      .Package("Lib").BoundTo("Lib").Done()
      .Depends("App", "Lib")
      .Build();
  }

  private static PackageModelDefinition StemAndLibModel()
  {
    return PackageModel.Named("Fixture")
      .Package("App").BoundTo("app").Done()
      .Package("Lib").BoundTo("Lib").Done()
      .Build();
  }

  private static PackageModelDefinition SourcePackageDependsModel()
  {
    return PackageModel.Named("Fixture")
      .Package("App").BoundTo("App").Done()
      .Package("Consumer").BoundTo("Consumer").Done()
      .Package("FromPackage").BoundTo("FromPackage").Done()
      .Depends("Consumer", "FromPackage")
      .Build();
  }

  private static PackageModelDefinition SourcePackageMergeModel()
  {
    return PackageModel.Named("Fixture")
      .Package("App").BoundTo("App").Done()
      .Package("Consumer").BoundTo("Consumer").Done()
      .Package("FromPackage").BoundTo("FromPackage").Done()
      .Merge("Consumer", "FromPackage")
      .Build();
  }

  private static PackageModelDefinition MuundoModel()
  {
    return PackageModel.Named("Muundo")
      .Package("Muundo").BoundTo("TimeWarp.Muundo").Done()
      .Package("Roslyn").In("Muundo").BoundTo("TimeWarp.Muundo.Roslyn").Done()
      .Package("Conformance").In("Muundo").BoundTo("TimeWarp.Muundo.Conformance").Done()
      .Package("RamaniPackages").BoundTo("TimeWarp.Ramani.Packages").Done()
      .Depends("Roslyn", "Muundo")
      .Depends("Conformance", "Muundo")
      .Depends("Conformance", "Roslyn")
      .Depends("Conformance", "RamaniPackages")
      .Build();
  }

  private static string Fixture(string name)
  {
    return Path.Combine(RepoRoot(), "tests", "timewarp-muundo-conformance-tests", "fixtures", name);
  }

  private static int LineOf(string directory, string relative, string marker)
  {
    string[] lines = File.ReadAllLines(Path.Combine(directory, relative));
    for (int index = 0; index < lines.Length; index++)
    {
      if (lines[index].Contains(marker, StringComparison.Ordinal)) return index + 1;
    }

    throw new InvalidOperationException($"'{marker}' was not found in '{relative}'.");
  }

  private static string RepoRoot()
  {
    DirectoryInfo? directory = new(Directory.GetCurrentDirectory());
    while (directory is not null)
    {
      if (File.Exists(Path.Combine(directory.FullName, "timewarp-muundo.slnx")))
      {
        return directory.FullName;
      }

      directory = directory.Parent;
    }

    throw new InvalidOperationException("Repository root was not found from the working directory.");
  }
}

} // namespace SolutionConformance_
