#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj
#:property JsonSerializerIsReflectionEnabledByDefault=true
#:property DynamicCodeSupport=true

#region Purpose
// A type compiled from the NuGet packages folder is marked, and can be left out.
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
public class SourcePackage_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<SourcePackage_Given_>();

  [Proves(typeof(NamespaceReader), nameof(NamespaceReader.Read))]
  public static async Task Included_Should_MarkTheNamespaceAndTheEdgeWithThePackageId()
  {
    NamespaceReadResult result = NamespaceReader.Read(Path.Combine(Fixture(), "source-package.slnx"));

    result.ProjectFailures.ShouldBeEmpty();
    result.Graph.Nodes.Select(node => node.Name).ToArray().ShouldBe(["Buyer", "Consumer", "FromPackage"]);
    ObservedNode fromPackage = Node(result, "FromPackage");
    fromPackage.Projects.ShouldBe(["app", "other"]);
    fromPackage.SourcePackageId.ShouldBe("muundo.source.only");
    Node(result, "Consumer").Projects.ShouldBe(["app"]);
    Node(result, "Consumer").SourcePackageId.ShouldBeNull();

    ObservedEdge[] uses = result.Graph.Edges
      .Where(observedEdge => observedEdge.From == "Consumer" && observedEdge.To == "FromPackage")
      .ToArray();
    uses.Length.ShouldBe(2);
    uses[0].SourcePackageId.ShouldBeNull();
    (uses[0].Evidence.ToSymbol ?? "").ShouldContain("Local");
    uses[0].Evidence.AdditionalCount.ShouldBe(1);
    ObservedEdge consumer = uses[1];
    consumer.Evidence.AdditionalCount.ShouldBe(0);
    consumer.Kind.ShouldBe(ObservedEdgeKind.NamespaceUse);
    consumer.SourcePackageId.ShouldBe("muundo.source.only");
    (consumer.Evidence.ToSymbol ?? "").ShouldContain("Packed");
    consumer.Evidence.File.ShouldBe("app/app.cs");
    Edge(result, "Buyer", "FromPackage").SourcePackageId.ShouldBe("muundo.source.only");
    await Task.CompletedTask;
  }

  [Proves(typeof(NamespaceReader), nameof(NamespaceReader.Read))]
  public static async Task PackageCode_Should_LeaveFrameworkUsesUntagged()
  {
    NamespaceReadResult namespaceReadResult = NamespaceReader.Read
    (
      Path.Combine(Fixture(), "source-package.slnx"),
      new NamespaceReadOptions { SolutionNamespacesOnly = false }
    );

    namespaceReadResult.ProjectFailures.ShouldBeEmpty();
    Edge(namespaceReadResult, "FromPackage", "System").SourcePackageId.ShouldBeNull();
    await Task.CompletedTask;
  }

  [Proves(typeof(NamespaceReader), nameof(NamespaceReader.Read))]
  public static async Task Excluded_Should_KeepOnlyOrdinaryUses()
  {
    NamespaceReadResult result = NamespaceReader.Read
    (
      Path.Combine(Fixture(), "source-package.slnx"),
      new NamespaceReadOptions { ExcludeSourcePackageTypes = true }
    );

    result.ProjectFailures.ShouldBeEmpty();
    result.Graph.Nodes.Select(node => node.Name).ToArray().ShouldBe(["Buyer", "Consumer", "FromPackage"]);
    Node(result, "FromPackage").SourcePackageId.ShouldBeNull();
    ObservedEdge ordinaryObservedEdge = result.Graph.Edges.Single();
    ordinaryObservedEdge.SourcePackageId.ShouldBeNull();
    (ordinaryObservedEdge.Evidence.ToSymbol ?? "").ShouldContain("Local");
    ordinaryObservedEdge.Evidence.AdditionalCount.ShouldBe(1);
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
    return Path.Combine(RepoRoot(), "tests", "timewarp-muundo-roslyn-tests", "fixtures", "source-package");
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
