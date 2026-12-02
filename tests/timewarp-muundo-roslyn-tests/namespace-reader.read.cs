#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj
#:property JsonSerializerIsReflectionEnabledByDefault=true
#:property DynamicCodeSupport=true

#region Purpose
// NamespaceReader.Read against fixture projects that use types across namespaces.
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
public class Read_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<Read_Given_>();

  [Proves(typeof(NamespaceReader), nameof(NamespaceReader.Read))]
  public static async Task Uses_Should_ReportEachKindAndSkipAUsingWithNoUse()
  {
    string fixture = Fixture("uses");
    string path = Path.Combine(fixture, "uses.slnx");
    NamespaceReadResult result = NamespaceReader.Read(path);

    result.ProjectFailures.ShouldBeEmpty();
    result.Graph.Nodes.Select(node => node.Name).ToArray().ShouldBe
    (
      [
        "Alpha",
        "Alpha.Nested",
        "Beta",
        "CycleA",
        "CycleB",
        "Delta",
        "Epsilon",
        "Gamma",
        "Shared",
        "Zeta"
      ]
    );
    result.Graph.Edges.Select(edge => edge.From + "->" + edge.To).ToArray().ShouldBe
    (
      [
        "Beta->Alpha",
        "Beta->Delta",
        "Beta->Epsilon",
        "Beta->Gamma",
        "CycleA->CycleB",
        "CycleB->CycleA"
      ]
    );
    result.Graph.Edges.Count(edge => edge.To == "Zeta").ShouldBe(0);
    result.Graph.Edges.Count(edge => edge.To.StartsWith("System", StringComparison.Ordinal)).ShouldBe(0);

    Node(result, "Alpha").Parent.ShouldBeNull();
    Node(result, "Alpha.Nested").Parent.ShouldBe("Alpha");
    Node(result, "Alpha").Projects.ShouldBe(["app"]);
    Node(result, "Shared").Projects.ShouldBe(["app", "other"]);
    Node(result, "Shared").SourcePackageId.ShouldBeNull();

    ObservedEdge alpha = Edge(result, "Beta", "Alpha");
    alpha.Kind.ShouldBe(ObservedEdgeKind.NamespaceUse);
    alpha.Evidence.File.ShouldBe("app/types.cs");
    alpha.Evidence.Line.ShouldBe(LineOf(fixture, "app/types.cs", ": Alpha.Animal"));
    alpha.Evidence.FromSymbol.ShouldBe("Beta.Dog");
    alpha.Evidence.ToSymbol.ShouldBe("Alpha.Animal");
    alpha.Evidence.AdditionalCount.ShouldBe(4);
    alpha.SourcePackageId.ShouldBeNull();

    (Edge(result, "Beta", "Delta").Evidence.ToSymbol ?? "").ShouldContain("Marker");
    Edge(result, "Beta", "Delta").Evidence.AdditionalCount.ShouldBe(0);
    Edge(result, "Beta", "Epsilon").Evidence.ToSymbol.ShouldBe("Epsilon.Item");
    Edge(result, "Beta", "Gamma").Evidence.AdditionalCount.ShouldBe(0);
    Edge(result, "CycleA", "CycleB").Evidence.AdditionalCount.ShouldBe(0);
    Edge(result, "CycleB", "CycleA").Evidence.AdditionalCount.ShouldBe(0);

    result.Graph.NamePairs.Count.ShouldBe(result.Graph.Edges.Count);
    string[] once = Names(result);
    Names(NamespaceReader.Read(path)).ShouldBe(once);
    Names(NamespaceReader.Read(fixture)).ShouldBe(once);
    await Task.CompletedTask;
  }

  [Proves(typeof(NamespaceReader), nameof(NamespaceReader.Read))]
  public static async Task OutsideNamespaces_Should_AppearWhenTheFilterIsOff()
  {
    string path = Path.Combine(Fixture("uses"), "uses.slnx");
    NamespaceReadResult wide = NamespaceReader.Read
    (
      path,
      new NamespaceReadOptions { SolutionNamespacesOnly = false }
    );

    ObservedEdge list = Edge(wide, "Beta", "System.Collections.Generic");
    list.Kind.ShouldBe(ObservedEdgeKind.NamespaceUse);
    (list.Evidence.ToSymbol ?? "").ShouldContain("List");
    Node(wide, "System.Collections.Generic").Parent.ShouldBe("System.Collections");
    Node(wide, "System.Collections").Parent.ShouldBe("System");
    Node(wide, "System").Parent.ShouldBeNull();
    Node(wide, "System").Projects.ShouldBeEmpty();
    Edge(wide, "Beta", "Alpha").Evidence.AdditionalCount.ShouldBe(4);
    await Task.CompletedTask;
  }

  [Proves(typeof(NamespaceReader), nameof(NamespaceReader.Read))]
  public static async Task PathThatIsNotASolution_Should_Throw()
  {
    string root = RepoRoot();
    Should.Throw<ArgumentException>(() => NamespaceReader.Read(Path.Combine(root, "readme.md")));
    Should.Throw<ArgumentException>(() => NamespaceReader.Read(" "));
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

  private static string[] Names(NamespaceReadResult result)
  {
    return result.Graph.Nodes.Select(node => node.Name).ToArray();
  }

  private static string Fixture(string name)
  {
    return Path.Combine(RepoRoot(), "tests", "timewarp-muundo-roslyn-tests", "fixtures", name);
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

  private static int LineOf(string solutionDirectory, string relativeFile, string fragment)
  {
    string path = Path.Combine(solutionDirectory, relativeFile.Replace('/', Path.DirectorySeparatorChar));
    string[] lines = File.ReadAllLines(path);
    for (int index = 0; index < lines.Length; index++)
    {
      if (lines[index].Contains(fragment, StringComparison.Ordinal)) return index + 1;
    }

    throw new InvalidOperationException($"'{fragment}' was not found in {relativeFile}.");
  }
}

}
