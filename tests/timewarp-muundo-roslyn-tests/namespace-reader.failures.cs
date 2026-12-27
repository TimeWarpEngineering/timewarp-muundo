#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj
#:property JsonSerializerIsReflectionEnabledByDefault=true
#:property DynamicCodeSupport=true

#region Purpose
// A project that fails to load or compile is reported, and the other projects are still read.
#endregion
#region Design
// A block namespace, not a file-scoped one: the runfile's top-level return has to sit above the
// namespace, and a file-scoped namespace cannot follow other members.
#endregion

#if !JARIBU_MULTI
return await TimeWarp.Jaribu.TestRunner.RunAllTests();
#endif

namespace NamespaceReader_
{

[TestTag("Reader")]
[Timeout(180000)]
public class Failures_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<Failures_Given_>();

  [Proves(typeof(NamespaceReader), nameof(NamespaceReader.Read))]
  public static async Task CompileErrorAndUnloadableProject_Should_BeReportedAndTheRestRead()
  {
    NamespaceReadResult result = NamespaceReader.Read(Path.Combine(Fixture(), "failures.slnx"));

    Edge(result, "Peer", "Stable").Kind.ShouldBe(ObservedEdgeKind.NamespaceUse);
    Edge(result, "Broken", "Stable").Kind.ShouldBe(ObservedEdgeKind.NamespaceUse);
    Node(result, "Stable").Projects.ShouldBe(["good"]);

    ProjectReadFailure bad = result.ProjectFailures.Single(failure => failure.Project == "bad");
    bad.Path.ShouldBe("bad/bad.csproj");
    bad.Diagnostics.ShouldContain(diagnostic => diagnostic.StartsWith("bad/bad.cs(5,24): error CS0029", StringComparison.Ordinal));

    ProjectReadFailure targetProjectReadFailure = result.ProjectFailures.Single(projectReadFailure => projectReadFailure.Project == "target");
    targetProjectReadFailure.Diagnostics[0].ShouldContain("Reference resolution failed");
    targetProjectReadFailure.Diagnostics.Skip(1).ShouldContain(message => message.Contains("error CS", StringComparison.Ordinal));
    result.LoadMessages.ShouldNotContain(message => message.Contains("Reference resolution failed", StringComparison.Ordinal));

    ProjectReadFailure unloadable = result.ProjectFailures.Single(failure => failure.Project == "unloadable");
    unloadable.Path.ShouldBe("unloadable/unloadable.csproj");
    unloadable.Diagnostics.ShouldContain(diagnostic => diagnostic.Contains("Data at the root level is invalid", StringComparison.Ordinal));
    unloadable.Diagnostics.ShouldNotContain(diagnostic => diagnostic.Contains("CS5001", StringComparison.Ordinal));
    result.LoadMessages.ShouldContain(message => message.Contains("Healthy project warning", StringComparison.Ordinal));
    result.ProjectFailures.Count(failure => failure.Project == "good").ShouldBe(0);
    await Task.CompletedTask;
  }

  private static ObservedNode Node(NamespaceReadResult result, string name)
  {
    return result.Graph.Nodes.Single(node => node.Name == name);
  }

  private static ObservedEdge Edge(NamespaceReadResult result, string from, string to)
  {
    return result.Graph.Edges.Single(edge => edge.From == from && edge.To == to);
  }

  private static string Fixture()
  {
    return Path.Combine(RepoRoot(), "tests", "timewarp-muundo-roslyn-tests", "fixtures", "failures");
  }

  private static string RepoRoot()
  {
    DirectoryInfo? directory = new(Directory.GetCurrentDirectory());
    while (directory is not null)
    {
      if (File.Exists(Path.Combine(directory.FullName, "timewarp-muundo.slnx"))) return directory.FullName;
      directory = directory.Parent;
    }

    throw new InvalidOperationException("Repository root was not found from the working directory.");
  }
}

}
