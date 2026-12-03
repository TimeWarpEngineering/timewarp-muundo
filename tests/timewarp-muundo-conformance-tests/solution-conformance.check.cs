#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo-conformance/timewarp-muundo-conformance.csproj
#:property JsonSerializerIsReflectionEnabledByDefault=true
#:property DynamicCodeSupport=true

#region Purpose
// SolutionConformance.Check against a fixture that crosses a forbidden edge and against this repository.
#endregion
#region Design
// A block namespace, not a file-scoped one: the runfile's top-level return has to sit above the
// namespace, and a file-scoped namespace cannot follow other members. The fixture sets AssemblyName
// to App and Lib so a match on the project file stem would miss the package and report no violation.
#endregion

using TimeWarp.Muundo.Conformance;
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
    result.UnclaimedNames.ShouldBeEmpty();
    result.MissingProjects.ShouldBeEmpty();
    result.ProjectFailures.ShouldBeEmpty();
    result.HasErrors.ShouldBeTrue();
    result.FailureMessage.ShouldBe(expected);
    InvalidOperationException exception = Should.Throw<InvalidOperationException>(() => result.ThrowIfFailed());
    exception.Message.ShouldBe(expected);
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
    result.HasErrors.ShouldBeFalse();
    result.FailureMessage.ShouldBeEmpty();
    string[] unclaimed = result.UnclaimedNames.Select(finding => finding.Name).ToArray();
    unclaimed.ShouldContain("TimeWarp.SourceGenerators");
    unclaimed.ShouldNotContain("TimeWarp.Muundo");
    unclaimed.ShouldNotContain("TimeWarp.Muundo.Roslyn");
    unclaimed.ShouldNotContain("TimeWarp.Muundo.Conformance");
    unclaimed.ShouldNotContain("TimeWarp.Ramani.Packages");
    result.UnclaimedNames.ShouldAllBe(finding => finding.IsError == false);
    result.ThrowIfFailed();
    await Task.CompletedTask;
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
