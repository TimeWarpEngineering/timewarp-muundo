#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo-conformance/timewarp-muundo-conformance.csproj
#:property JsonSerializerIsReflectionEnabledByDefault=true
#:property DynamicCodeSupport=true

#region Purpose
// Verify that an unreadable project is reported with its path.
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
public class Failures_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<Failures_Given_>();

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task UnknownPackageKind_Should_FailOnlyWhenTheReferenceNeedsAKnownKind()
  {
    string root = Directory.CreateTempSubdirectory("muundo-unknown-").FullName;
    try
    {
      string project = Path.Combine(root, "app.csproj");
      await File.WriteAllTextAsync(project, """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <TargetFramework>net11.0</TargetFramework>
            <AssemblyName>Consumer</AssemblyName>
          </PropertyGroup>
          <ItemGroup><PackageReference Include="Library" Version="1.0.0" /></ItemGroup>
        </Project>
        """);

      PackageModelDefinition dependsPackageModelDefinition = PackageModel.Named("Fixture")
        .Package("App").BoundTo("Consumer").Done()
        .Package("Lib").BoundTo("Library").Done()
        .Depends("App", "Lib")
        .Build();
      ConformanceCheckResult conformanceCheckResult = SolutionConformance.Check(dependsPackageModelDefinition, project);
      UnknownPackageKind unknownPackageKind = conformanceCheckResult.UnknownPackageKinds.ShouldHaveSingleItem();
      unknownPackageKind.Project.ShouldBe("app");
      unknownPackageKind.PackageId.ShouldBe("Library");
      unknownPackageKind.Reason.ShouldBe(UnknownPackageKindReason.AssetsFileAbsent);
      conformanceCheckResult.UnknownKindErrors.ShouldHaveSingleItem().ShouldBe(unknownPackageKind);
      conformanceCheckResult.Violations.ShouldBeEmpty();
      conformanceCheckResult.HasErrors.ShouldBeTrue();
      conformanceCheckResult.Errors.ShouldContain(error => error.Contains(nameof(UnknownPackageKindReason.AssetsFileAbsent), StringComparison.Ordinal));
      conformanceCheckResult.FailureMessage.ShouldBe(string.Join('\n', conformanceCheckResult.Errors));

      ConformanceCheckResult projectOnlyConformanceCheckResult = SolutionConformance.Check(dependsPackageModelDefinition, project, new ConformanceCheckOptions { ProjectOnly = true });
      projectOnlyConformanceCheckResult.UnknownKindErrors.ShouldHaveSingleItem().ShouldBe(unknownPackageKind);
      projectOnlyConformanceCheckResult.HasErrors.ShouldBeTrue();

      PackageModelDefinition unboundPackageModelDefinition = PackageModel.Named("Fixture").Package("App").BoundTo("Consumer").Done().Build();
      ConformanceCheckResult unboundConformanceCheckResult = SolutionConformance.Check(unboundPackageModelDefinition, project);
      unboundConformanceCheckResult.UnknownPackageKinds.ShouldHaveSingleItem().ShouldBe(unknownPackageKind);
      unboundConformanceCheckResult.UnknownKindErrors.ShouldBeEmpty();
      unboundConformanceCheckResult.FailureMessage.ShouldNotContain(nameof(UnknownPackageKindReason.AssetsFileAbsent));

      PackageModelDefinition refusedPackageModelDefinition = PackageModel.Named("Fixture")
        .Package("App").BoundTo("Consumer").Done()
        .Package("Lib").BoundTo("Library").Done()
        .Build();
      ConformanceCheckResult refusedConformanceCheckResult = SolutionConformance.Check(refusedPackageModelDefinition, project);
      refusedConformanceCheckResult.Violations.ShouldHaveSingleItem().RuleId.ShouldBe("PK010");
      refusedConformanceCheckResult.UnknownKindErrors.ShouldBeEmpty();
    }
    finally
    {
      Directory.Delete(root, recursive: true);
    }
  }

  [Proves(typeof(SolutionConformance), nameof(SolutionConformance.Check))]
  public static async Task MalformedProject_Should_FailOnceWithItsPath()
  {
    string root = Directory.CreateTempSubdirectory("muundo-check-").FullName;
    try
    {
      string project = Path.Combine(root, "broken.csproj");
      await File.WriteAllTextAsync(project, "<Project>");

      string app = Path.Combine(root, "app.csproj");
      await File.WriteAllTextAsync(app, """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup><TargetFramework>net11.0</TargetFramework></PropertyGroup>
          <ItemGroup><ProjectReference Include="broken.csproj" /></ItemGroup>
        </Project>
        """);

      PackageModelDefinition packageModelDefinition = PackageModel.Named("Fixture").Package("Broken").BoundTo("broken").Done().Build();
      ConformanceCheckResult conformanceCheckResult = SolutionConformance.Check(packageModelDefinition, app);

      conformanceCheckResult.HasErrors.ShouldBeTrue();
      conformanceCheckResult.ProjectFailures.ShouldHaveSingleItem().Path.ShouldBe("broken.csproj");
      conformanceCheckResult.FailureMessage.ShouldContain("Project 'broken' at broken.csproj failed");
      conformanceCheckResult.FailureMessage.ShouldContain
      (
        "Project reference app -> broken at app.csproj:3 cannot be judged because the target is missing, unreadable, or outside the project set."
      );
    }
    finally
    {
      Directory.Delete(root, recursive: true);
    }
  }
}

}
