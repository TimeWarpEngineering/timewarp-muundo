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
  public static async Task MalformedProject_Should_FailOnceWithItsPath()
  {
    string root = Directory.CreateTempSubdirectory("muundo-check-").FullName;
    try
    {
      string project = Path.Combine(root, "broken.csproj");
      await File.WriteAllTextAsync(project, "<Project>");

      PackageModelDefinition packageModelDefinition = PackageModel.Named("Fixture").Package("Broken").BoundTo("broken").Done().Build();
      ConformanceCheckResult conformanceCheckResult = SolutionConformance.Check(packageModelDefinition, project);

      conformanceCheckResult.HasErrors.ShouldBeTrue();
      conformanceCheckResult.ProjectFailures.ShouldHaveSingleItem().Path.ShouldBe("broken.csproj");
      conformanceCheckResult.FailureMessage.ShouldContain("Project 'broken' at broken.csproj failed");
    }
    finally
    {
      Directory.Delete(root, recursive: true);
    }
  }
}

}
