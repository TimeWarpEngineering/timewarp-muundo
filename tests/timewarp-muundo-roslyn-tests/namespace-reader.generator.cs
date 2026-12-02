#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj
#:property JsonSerializerIsReflectionEnabledByDefault=true
#:property DynamicCodeSupport=true

#region Purpose
// Source-generated trees are included unless the caller leaves them out.
#endregion
#region Design
// A block namespace, not a file-scoped one: the runfile's top-level return has to sit above the
// namespace, and a file-scoped namespace cannot follow other members.
// The fixture is restored and built once so the generator assembly is on disk before the read.
#endregion

#if !JARIBU_MULTI
return await TimeWarp.Jaribu.TestRunner.RunAllTests();
#endif

namespace NamespaceReader_
{

[TestTag("Reader")]
[Timeout(180000)]
public class Generated_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<Generated_Given_>();

  public static async Task SetupOnce()
  {
    string solution = Path.Combine(Fixture(), "generated.slnx");
    CommandOutput restore = await DotNet.Restore(solution)
      .WithNoValidation()
      .CaptureAsync();
    restore.Success.ShouldBeTrue(restore.Combined);
    CommandOutput build = await DotNet.Build(solution)
      .WithNoRestore()
      .WithNoValidation()
      .CaptureAsync();
    build.Success.ShouldBeTrue(build.Combined);
  }

  [Proves(typeof(NamespaceReader), nameof(NamespaceReader.Read))]
  public static async Task Included_Should_KeepTheGeneratedNamespaceAndACheckedInGFile()
  {
    NamespaceReadResult result = NamespaceReader.Read(Path.Combine(Fixture(), "generated.slnx"));

    result.ProjectFailures.ShouldBeEmpty();
    Edge(result, "Emitted", "AppNs").Kind.ShouldBe(ObservedEdgeKind.NamespaceUse);
    (Edge(result, "Emitted", "AppNs").Evidence.ToSymbol ?? "").ShouldContain("Marker");
    Edge(result, "CheckedIn", "AppNs").Kind.ShouldBe(ObservedEdgeKind.NamespaceUse);
    Node(result, "CheckedIn").Projects.ShouldBe(["app"]);
    await Task.CompletedTask;
  }

  [Proves(typeof(NamespaceReader), nameof(NamespaceReader.Read))]
  public static async Task Excluded_Should_DropOnlyTheGeneratedTree()
  {
    NamespaceReadResult result = NamespaceReader.Read
    (
      Path.Combine(Fixture(), "generated.slnx"),
      new NamespaceReadOptions { ExcludeGeneratedCode = true }
    );

    result.ProjectFailures.ShouldBeEmpty();
    result.Graph.Nodes.Select(node => node.Name).ShouldNotContain("Emitted");
    result.Graph.Edges.Count(edge => edge.From == "Emitted").ShouldBe(0);
    Edge(result, "CheckedIn", "AppNs").Evidence.File.ShouldBe("app/checked-in.g.cs");
    await Task.CompletedTask;
  }

  [Proves(typeof(NamespaceReader), nameof(NamespaceReader.Read))]
  public static async Task Excluded_Should_DropSdkDocumentsUnderObj()
  {
    string path = Path.Combine(Fixture(), "generated.slnx");
    NamespaceReadResult included = NamespaceReader.Read
    (
      path,
      new NamespaceReadOptions { SolutionNamespacesOnly = false }
    );
    Edge(included, "<global>", "System.Runtime.Versioning").Kind.ShouldBe(ObservedEdgeKind.NamespaceUse);

    NamespaceReadResult excluded = NamespaceReader.Read
    (
      path,
      new NamespaceReadOptions { ExcludeGeneratedCode = true, SolutionNamespacesOnly = false }
    );

    excluded.ProjectFailures.ShouldBeEmpty();
    excluded.Graph.Edges.Count(edge => edge.To == "System.Runtime.Versioning").ShouldBe(0);
    excluded.Graph.Edges.Count(edge => edge.From == "<global>").ShouldBe(0);
    Edge(excluded, "CheckedIn", "AppNs").Evidence.File.ShouldBe("app/checked-in.g.cs");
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
    return Path.Combine(RepoRoot(), "tests", "timewarp-muundo-roslyn-tests", "fixtures", "generated");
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
