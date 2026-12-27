#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo/timewarp-muundo.csproj
#:project $(SourceDirectory)timewarp-muundo-pele/timewarp-muundo-pele.csproj

#region Purpose
// ObservedPackageDiagram.ToDiagram: nesting, edge kinds, the violation overlay, and the two options.
#endregion
#region Design
// A block namespace, not a file-scoped one: the runfile's top-level return has to sit above the
// namespace, and a file-scoped namespace cannot follow other members.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace ObservedPackageDiagram_
{

[TestTag("Pele")]
public class ToDiagram_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<ToDiagram_Given_>();

  [Proves(typeof(ObservedPackageDiagram), nameof(ObservedPackageDiagram.ToDiagram))]
  public static async Task CleanFixture_Should_NestProjectsAndStyleEdgesByKind()
  {
    PackageDiagram diagram = ObservedPackageDiagram.ToDiagram(ReadFixture("clean").Graph);

    PackageNode source = Package(diagram, "source");
    source.Stereotype.ShouldBe("folder");
    source.ParentId.ShouldBeNull();
    Package(diagram, "app").ParentId.ShouldBe("source");
    Package(diagram, "app").Stereotype.ShouldBe("project");
    Package(diagram, "lib").ParentId.ShouldBe("source");
    PackageNode shouldly = Package(diagram, "Shouldly");
    shouldly.ParentId.ShouldBeNull();
    shouldly.Stereotype.ShouldBe("package");

    PackageEdge project = Edge(diagram, "app", "lib");
    project.PackageEdgeKind.ShouldBe(PackageEdgeKind.Dependency);
    project.PackageEdgeStatus.ShouldBe(PackageEdgeStatus.Observed);
    PackageEdge package = Edge(diagram, "app", "Shouldly");
    package.PackageEdgeKind.ShouldBe(PackageEdgeKind.Import);
    package.PackageEdgeStatus.ShouldBe(PackageEdgeStatus.Observed);
    await Task.CompletedTask;
  }

  [Proves(typeof(ObservedPackageDiagram), nameof(ObservedPackageDiagram.ToDiagram))]
  public static async Task ViolationPair_Should_MarkThatEdgeOnly()
  {
    ObservedGraph graph = Projects();
    PackageDiagram diagram = ObservedPackageDiagram.ToDiagram(graph, [new ObservedNamePair("app", "lib")]);

    Edge(diagram, "app", "lib").PackageEdgeStatus.ShouldBe(PackageEdgeStatus.Violation);
    Edge(diagram, "app", "Shouldly").PackageEdgeStatus.ShouldBe(PackageEdgeStatus.Observed);
    diagram.Edges.Count.ShouldBe(2);
    await Task.CompletedTask;
  }

  public static async Task UnmatchedViolation_Should_AddNoEdge()
  {
    PackageDiagram diagram = ObservedPackageDiagram.ToDiagram(Projects(), [new ObservedNamePair("lib", "app")]);
    diagram.Edges.ShouldAllBe(edge => edge.PackageEdgeStatus == PackageEdgeStatus.Observed);
    await Task.CompletedTask;
  }

  public static async Task OmitPackageNodes_Should_DropPackageNodesAndTheirEdges()
  {
    PackageDiagram diagram = ObservedPackageDiagram.ToDiagram
    (
      Projects(),
      new PackageDiagramOptions { OmitPackageNodes = true }
    );

    diagram.Packages.Select(node => node.Id).ShouldNotContain("Shouldly");
    PackageEdge edge = diagram.Edges.ShouldHaveSingleItem();
    edge.FromId.ShouldBe("app");
    edge.ToId.ShouldBe("lib");
    await Task.CompletedTask;
  }

  public static async Task SourcePackageAndNamespaceUse_Should_MapToMergeAndAccess()
  {
    ObservedGraph graph = new
    (
      [
        Node("app", ObservedNodeKind.Project, null),
        Node("Source.Only", ObservedNodeKind.Package, null),
        Node("App.Client", ObservedNodeKind.Namespace, "App"),
        Node("App.Domain", ObservedNodeKind.Namespace, "App"),
      ],
      [
        Link("app", "Source.Only", ObservedEdgeKind.SourcePackage),
        Link("App.Client", "App.Domain", ObservedEdgeKind.NamespaceUse),
      ]
    );

    PackageDiagram diagram = ObservedPackageDiagram.ToDiagram(graph);
    Edge(diagram, "app", "Source.Only").PackageEdgeKind.ShouldBe(PackageEdgeKind.Merge);
    Edge(diagram, "App.Client", "App.Domain").PackageEdgeKind.ShouldBe(PackageEdgeKind.Access);
    Package(diagram, "App.Client").ParentId.ShouldBe("App");
    Package(diagram, "App").Stereotype.ShouldBe("namespace");
    await Task.CompletedTask;
  }

  public static async Task NamespaceDepth_Should_FoldDeeperNamesAndDropASelfEdge()
  {
    PackageDiagram diagram = ObservedPackageDiagram.ToDiagram
    (
      Namespaces(),
      [new ObservedNamePair("A.B.C", "X")],
      new PackageDiagramOptions { NamespaceDepth = 1 }
    );

    diagram.Packages.Select(node => node.Id).OrderBy(id => id, StringComparer.Ordinal).ToArray()
      .ShouldBe(["A", "X"]);
    diagram.Edges.ShouldHaveSingleItem();
    PackageEdge edge = Edge(diagram, "A", "X");
    edge.PackageEdgeKind.ShouldBe(PackageEdgeKind.Access);
    edge.PackageEdgeStatus.ShouldBe(PackageEdgeStatus.Violation);
    await Task.CompletedTask;
  }

  public static async Task NamespaceDepth_Should_KeepTheAncestorAndMatchACollapsedPair()
  {
    PackageDiagram diagram = ObservedPackageDiagram.ToDiagram
    (
      Namespaces(),
      [new ObservedNamePair("A.B", "X")],
      new PackageDiagramOptions { NamespaceDepth = 2 }
    );

    Package(diagram, "A.B").ParentId.ShouldBe("A");
    diagram.Packages.Select(node => node.Id).ShouldNotContain("A.B.C");
    Edge(diagram, "A.B", "X").PackageEdgeStatus.ShouldBe(PackageEdgeStatus.Violation);
    Edge(diagram, "A.B", "A").PackageEdgeStatus.ShouldBe(PackageEdgeStatus.Observed);
    await Task.CompletedTask;
  }

  public static async Task DottedProjectName_Should_StayWholeWhenNamespacesCollapse()
  {
    ObservedGraph graph = new
    (
      [
        Node("A.B", ObservedNodeKind.Project, null),
        Node("A.B.C", ObservedNodeKind.Namespace, "A.B"),
      ],
      [Link("A.B.C", "A.B", ObservedEdgeKind.NamespaceUse)]
    );

    PackageDiagram diagram = ObservedPackageDiagram.ToDiagram
    (
      graph,
      new PackageDiagramOptions { NamespaceDepth = 1 }
    );

    Package(diagram, "A.B").Stereotype.ShouldBe("project");
    Package(diagram, "A").Stereotype.ShouldBe("namespace");
    diagram.Edges.ShouldBeEmpty();
    await Task.CompletedTask;
  }

  public static async Task NestedSolutionFolder_Should_BecomeAFolderChain()
  {
    ObservedGraph graph = new([Node("app", ObservedNodeKind.Project, "source/app")], []);
    PackageDiagram diagram = ObservedPackageDiagram.ToDiagram(graph);

    Package(diagram, "source").ParentId.ShouldBeNull();
    Package(diagram, "source").Label.ShouldBe("source");
    PackageNode inner = Package(diagram, "source/app");
    inner.Label.ShouldBe("app");
    inner.ParentId.ShouldBe("source");
    inner.Stereotype.ShouldBe("folder");
    Package(diagram, "app").ParentId.ShouldBe("source/app");
    await Task.CompletedTask;
  }

  public static async Task ProjectNamedLikeItsFolder_Should_NotParentItself()
  {
    ObservedGraph graph = new([Node("source", ObservedNodeKind.Project, "source")], []);
    PackageDiagram diagram = ObservedPackageDiagram.ToDiagram(graph);

    PackageNode project = diagram.Packages.Single(node => node.Stereotype == "project");
    PackageNode folder = diagram.Packages.Single(node => node.Stereotype == "folder");
    project.Id.ShouldBe("project:source");
    folder.Id.ShouldBe("folder:source");
    project.ParentId.ShouldBe(folder.Id);
    project.Label.ShouldBe("source");
    await Task.CompletedTask;
  }

  public static async Task TitleAndDirection_Should_CopyOntoTheDiagram()
  {
    PackageDiagram diagram = ObservedPackageDiagram.ToDiagram
    (
      Projects(),
      new PackageDiagramOptions { Title = "Clean", Direction = "LR" }
    );

    diagram.Title.ShouldBe("Clean");
    diagram.Direction.ShouldBe(TimeWarp.Pele.Direction.LR);
    await Task.CompletedTask;
  }

  public static async Task NamespaceDepthBelowOne_Should_Throw()
  {
    PackageDiagramOptions options = new() { NamespaceDepth = 0 };
    Should.Throw<ArgumentOutOfRangeException>(() => ObservedPackageDiagram.ToDiagram(Projects(), options));
    await Task.CompletedTask;
  }

  public static async Task NullGraph_Should_Throw()
  {
    Should.Throw<ArgumentNullException>(() => ObservedPackageDiagram.ToDiagram(null!));
    await Task.CompletedTask;
  }

  public static async Task NullViolations_Should_Throw()
  {
    IEnumerable<ObservedNamePair> violations = null!;
    Should.Throw<ArgumentNullException>
    (
      () => ObservedPackageDiagram.ToDiagram(Projects(), violations)
    );
    await Task.CompletedTask;
  }

  private static ObservedGraph Projects()
  {
    return new ObservedGraph
    (
      [
        Node("app", ObservedNodeKind.Project, "source"),
        Node("lib", ObservedNodeKind.Project, "source"),
        Node("Shouldly", ObservedNodeKind.Package, null),
      ],
      [
        Link("app", "lib", ObservedEdgeKind.ProjectReference),
        Link("app", "Shouldly", ObservedEdgeKind.PackageReference),
      ]
    );
  }

  private static ObservedGraph Namespaces()
  {
    return new ObservedGraph
    (
      [
        Node("A", ObservedNodeKind.Namespace, null),
        Node("A.B", ObservedNodeKind.Namespace, "A"),
        Node("A.B.C", ObservedNodeKind.Namespace, "A.B"),
        Node("X", ObservedNodeKind.Namespace, null),
      ],
      [
        Link("A.B.C", "A.B", ObservedEdgeKind.NamespaceUse),
        Link("A.B.C", "X", ObservedEdgeKind.NamespaceUse),
        Link("A.B", "A", ObservedEdgeKind.NamespaceUse),
      ]
    );
  }

  private static SolutionReadResult ReadFixture(string name)
  {
    string fixture = Path.Combine(RepoRoot(), "tests", "timewarp-muundo-tests", "fixtures", name);
    return SolutionReader.Read(Path.Combine(fixture, name + ".slnx"));
  }

  private static ObservedNode Node(string name, ObservedNodeKind kind, string? parent)
  {
    return new ObservedNode(name, kind, parent);
  }

  private static ObservedEdge Link(string from, string to, ObservedEdgeKind kind)
  {
    return new ObservedEdge(from, to, kind, new GraphEvidence("test.cs", 1));
  }

  private static PackageNode Package(PackageDiagram diagram, string id)
  {
    return diagram.Packages.Single(node => node.Id == id);
  }

  private static PackageEdge Edge(PackageDiagram diagram, string from, string to)
  {
    return diagram.Edges.Single(edge => edge.FromId == from && edge.ToId == to);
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

}
