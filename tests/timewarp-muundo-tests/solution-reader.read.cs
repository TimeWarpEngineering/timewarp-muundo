#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo/timewarp-muundo.csproj

#region Purpose
// SolutionReader.Read against fixture solutions, a project, a directory with no solution, and this repository.
#endregion
#region Design
// A block namespace, not a file-scoped one: the runfile's top-level return has to sit above the
// namespace, and a file-scoped namespace cannot follow other members.
#endregion

#if !JARIBU_MULTI
return await TimeWarp.Jaribu.TestRunner.RunAllTests();
#endif

namespace SolutionReader_
{

[TestTag("Reader")]
public class Read_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<Read_Given_>();

  public static async Task CleanSolution_Should_ReportProjectsPackagesParentsAndNamePairs()
  {
    string fixture = Fixture("clean");
    SolutionReadResult result = SolutionReader.Read(Path.Combine(fixture, "clean.slnx"));

    result.Graph.Nodes.Select(node => node.Name).ToArray().ShouldBe(["Shouldly", "app", "lib"]);
    Node(result, "app").Kind.ShouldBe(ObservedNodeKind.Project);
    Node(result, "app").Parent.ShouldBe("source");
    Node(result, "lib").Parent.ShouldBe("source");
    Node(result, "Shouldly").Kind.ShouldBe(ObservedNodeKind.Package);
    Node(result, "Shouldly").Parent.ShouldBeNull();

    ObservedEdge project = Edge(result, "app", "lib");
    project.Kind.ShouldBe(ObservedEdgeKind.ProjectReference);
    project.Evidence.File.ShouldBe("app/app.csproj");
    project.Evidence.Line.ShouldBe(LineOf(fixture, "app/app.csproj", "ProjectReference Include=\"../lib/lib.csproj\""));

    ObservedEdge package = Edge(result, "app", "Shouldly");
    package.Kind.ShouldBe(ObservedEdgeKind.PackageReference);
    package.Evidence.File.ShouldBe("app/app.csproj");
    result.UnknownPackageKinds.ShouldHaveSingleItem();
    result.UnknownPackageKinds[0].Project.ShouldBe("app");
    result.UnknownPackageKinds[0].PackageId.ShouldBe("Shouldly");
    result.UnknownPackageKinds[0].Reason.ShouldBe(UnknownPackageKind.AssetsFileAbsent);
    result.MissingProjects.ShouldBeEmpty();
    result.UnresolvedReferences.ShouldBeEmpty();
    result.Graph.Nodes.Select(node => node.Name).ShouldNotContain("TimeWarp.SourceGenerators");

    result.Graph.NamePairs.Count.ShouldBe(result.Graph.Edges.Count);
    result.Graph.NamePairs[0].ShouldBe(new ObservedNamePair(result.Graph.Edges[0].From, result.Graph.Edges[0].To));
    result.Graph.NamePairs[1].ShouldBe(new ObservedNamePair(result.Graph.Edges[1].From, result.Graph.Edges[1].To));

    SolutionReadResult fromDirectory = SolutionReader.Read(fixture);
    fromDirectory.Graph.Nodes.Select(node => node.Name).ToArray()
      .ShouldBe(result.Graph.Nodes.Select(node => node.Name).ToArray());
    await Task.CompletedTask;
  }

  public static async Task SameSolution_Should_ReturnTheSameOrder()
  {
    string path = Path.Combine(Fixture("clean"), "clean.slnx");
    string[] once = Names(SolutionReader.Read(path));
    string[] twice = Names(SolutionReader.Read(path));
    twice.ShouldBe(once);
    string[] sorted = once.OrderBy(name => name, StringComparer.Ordinal).ToArray();
    once.ShouldBe(sorted);
    await Task.CompletedTask;
  }

  public static async Task MissingProject_Should_BeReportedAndNotThrown()
  {
    SolutionReadResult result = SolutionReader.Read(Path.Combine(Fixture("missing"), "missing.slnx"));

    result.Graph.Nodes.Select(node => node.Name).ToArray().ShouldBe(["app", "gone"]);
    Node(result, "gone").Parent.ShouldBe("projects");
    Node(result, "gone").Kind.ShouldBe(ObservedNodeKind.Project);
    result.Graph.Edges.ShouldBeEmpty();
    MissingProject missing = result.MissingProjects.ShouldHaveSingleItem();
    missing.Path.ShouldBe("gone/gone.csproj");
    missing.SolutionFile.ShouldBe("missing.slnx");
    missing.Line.ShouldBeGreaterThan(0);
    await Task.CompletedTask;
  }

  public static async Task DirectoryBuildProps_Should_ContributeTheReference()
  {
    string fixture = Fixture("props");
    SolutionReadResult result = SolutionReader.Read(Path.Combine(fixture, "props.slnx"));

    ObservedEdge edge = result.Graph.Edges.ShouldHaveSingleItem();
    edge.From.ShouldBe("app");
    edge.To.ShouldBe("From.Props");
    edge.Kind.ShouldBe(ObservedEdgeKind.PackageReference);
    edge.Evidence.File.ShouldBe("Directory.Build.props");
    edge.Evidence.Line.ShouldBe(LineOf(fixture, "Directory.Build.props", "Include=\"From.Props\""));
    Node(result, "app").Parent.ShouldBe("apps");
    result.Graph.Nodes.Select(node => node.Name).ShouldNotContain("Shouldly");
    result.UnknownPackageKinds.ShouldHaveSingleItem().Reason.ShouldBe(UnknownPackageKind.AssetsFileAbsent);
    await Task.CompletedTask;
  }

  public static async Task SourcePackage_Should_BeDistinctFromANormalPackage()
  {
    SolutionReadResult result = SolutionReader.Read(Path.Combine(Fixture("source-package"), "source-package.slnx"));

    result.Graph.Nodes.Select(node => node.Name).ToArray()
      .ShouldBe(["Absent.Package", "Content.Files", "Normal.Library", "Source.Only", "app", "broken"]);
    Edge(result, "app", "Normal.Library").Kind.ShouldBe(ObservedEdgeKind.PackageReference);
    Edge(result, "app", "Source.Only").Kind.ShouldBe(ObservedEdgeKind.SourcePackage);
    Edge(result, "app", "Content.Files").Kind.ShouldBe(ObservedEdgeKind.SourcePackage);
    result.MissingProjects.ShouldBeEmpty();
    await Task.CompletedTask;
  }

  public static async Task ThisRepository_Should_Read()
  {
    SolutionReadResult result = SolutionReader.Read(RepoRoot());

    Node(result, "timewarp-muundo").Kind.ShouldBe(ObservedNodeKind.Project);
    Node(result, "timewarp-muundo").Parent.ShouldBe("source");
    Node(result, "timewarp-muundo-tests").Kind.ShouldBe(ObservedNodeKind.Project);
    Node(result, "timewarp-muundo-tests").Parent.ShouldBe("tests");
    Edge(result, "timewarp-muundo-tests", "timewarp-muundo").Kind.ShouldBe(ObservedEdgeKind.ProjectReference);
    ObservedEdge generators = Edge(result, "timewarp-muundo", "TimeWarp.SourceGenerators");
    generators.Kind.ShouldBe(ObservedEdgeKind.PackageReference);
    generators.Evidence.File.ShouldBe("Directory.Build.props");
    result.MissingProjects.ShouldBeEmpty();
    result.UnresolvedReferences.ShouldBeEmpty();
    result.UnlistedProjects.ShouldContain("tests/timewarp-muundo-tests/fixtures/clean/app/app.csproj");
    result.UnlistedProjects.ShouldNotContain("source/timewarp-muundo/timewarp-muundo.csproj");
    result.UnlistedProjects.ShouldAllBe(path => !path.Contains("/bin/") && !path.Contains("/obj/") && !path.Contains("/."));
    string[] once = Names(result);
    string[] twice = Names(SolutionReader.Read(RepoRoot()));
    twice.ShouldBe(once);
    await Task.CompletedTask;
  }

  public static async Task PackageAbsent_Should_StayAPackageReference()
  {
    SolutionReadResult result = SolutionReader.Read(Path.Combine(Fixture("source-package"), "source-package.slnx"));

    ObservedEdge edge = Edge(result, "app", "Absent.Package");
    edge.Kind.ShouldBe(ObservedEdgeKind.PackageReference);
    UnknownPackageKind unknown = result.UnknownPackageKinds.Single
    (
      kind => kind.Project == "app" && kind.PackageId == "Absent.Package"
    );
    unknown.Reason.ShouldBe(UnknownPackageKind.PackageAbsent);
    await Task.CompletedTask;
  }

  public static async Task AssetsFileUnreadable_Should_StayAPackageReference()
  {
    SolutionReadResult result = SolutionReader.Read(Path.Combine(Fixture("source-package"), "source-package.slnx"));

    ObservedEdge edge = Edge(result, "broken", "Absent.Package");
    edge.Kind.ShouldBe(ObservedEdgeKind.PackageReference);
    UnknownPackageKind unknown = result.UnknownPackageKinds.Single(kind => kind.Project == "broken");
    unknown.PackageId.ShouldBe("Absent.Package");
    unknown.Reason.ShouldBe(UnknownPackageKind.AssetsFileUnreadable);
    await Task.CompletedTask;
  }

  public static async Task RepeatedProjectName_Should_NameBothPaths()
  {
    string fixture = Fixture("duplicate-name");
    InvalidOperationException exception = Should.Throw<InvalidOperationException>
    (
      () => SolutionReader.Read(Path.Combine(fixture, "duplicate-name.slnx"))
    );
    exception.Message.ShouldContain("app");
    exception.Message.ShouldContain("one/app/app.csproj");
    exception.Message.ShouldContain("two/app/app.csproj");
    await Task.CompletedTask;
  }

  public static async Task RepeatedProjectPath_Should_BeReadOnce()
  {
    string fixture = Fixture("duplicate-path");
    SolutionReadResult result = SolutionReader.Read(Path.Combine(fixture, "duplicate-path.slnx"));

    result.Graph.Nodes.Select(node => node.Name).ToArray().ShouldBe(["Shouldly", "app"]);
    result.Graph.Edges.ShouldHaveSingleItem();
    result.MissingProjects.ShouldBeEmpty();
    await Task.CompletedTask;
  }

  public static async Task ReferenceDeclaredTwice_Should_KeepTheEarliestEvidence()
  {
    string fixture = Fixture("twice");
    SolutionReadResult result = SolutionReader.Read(Path.Combine(fixture, "twice.slnx"));

    ObservedEdge edge = result.Graph.Edges.ShouldHaveSingleItem();
    edge.From.ShouldBe("app");
    edge.To.ShouldBe("From.Props");
    edge.Kind.ShouldBe(ObservedEdgeKind.PackageReference);
    edge.Evidence.File.ShouldBe("Directory.Build.props");
    edge.Evidence.Line.ShouldBe(LineOf(fixture, "Directory.Build.props", "Include=\"From.Props\""));
    edge.Evidence.Line.ShouldBeLessThan(LaterLine(fixture, "Directory.Build.props", "Include=\"From.Props\""));
    await Task.CompletedTask;
  }

  public static async Task PropertyInclude_Should_StayOffTheGraphAndBeReported()
  {
    string fixture = Fixture("unresolved");
    SolutionReadResult result = SolutionReader.Read(Path.Combine(fixture, "unresolved.slnx"));

    result.Graph.Nodes.Select(node => node.Name).ToArray().ShouldBe(["app", "lib"]);
    ObservedEdge kept = result.Graph.Edges.ShouldHaveSingleItem();
    kept.From.ShouldBe("app");
    kept.To.ShouldBe("lib");
    kept.Kind.ShouldBe(ObservedEdgeKind.ProjectReference);
    kept.Evidence.File.ShouldBe("app/app.csproj");
    kept.Evidence.Line.ShouldBe(LineOf(fixture, "app/app.csproj", "Include=\"$(SourceDirectory)../lib/lib.csproj\""));
    result.Graph.NamePairs.ShouldHaveSingleItem().To.ShouldBe("lib");
    result.UnknownPackageKinds.ShouldBeEmpty();
    result.MissingProjects.ShouldBeEmpty();

    result.UnresolvedReferences.Count.ShouldBe(2);
    UnresolvedReference package = result.UnresolvedReferences[0];
    package.Kind.ShouldBe(UnresolvedReferenceKind.Package);
    package.Include.ShouldBe("$(MuundoUnresolvedFixturePackageId)");
    package.File.ShouldBe("Directory.Build.props");
    package.Line.ShouldBe(LineOf(fixture, "Directory.Build.props", "Include=\"$(MuundoUnresolvedFixturePackageId)\""));

    UnresolvedReference project = result.UnresolvedReferences[1];
    project.Kind.ShouldBe(UnresolvedReferenceKind.Project);
    project.Include.ShouldBe("$(DevToolsProject)");
    project.File.ShouldBe("app/app.csproj");
    project.Line.ShouldBe(LineOf(fixture, "app/app.csproj", "Include=\"$(DevToolsProject)\""));
    await Task.CompletedTask;
  }

  public static async Task PathThatIsNotASolution_Should_Throw()
  {
    string root = RepoRoot();
    Should.Throw<ArgumentException>(() => SolutionReader.Read(Path.Combine(root, "readme.md")));
    Should.Throw<ArgumentException>(() => SolutionReader.Read(Path.Combine(root, "no-such-directory")));
    Should.Throw<ArgumentException>(() => SolutionReader.Read(" "));
    string empty = Path.Combine(Path.GetTempPath(), "muundo-empty-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(empty);
    try
    {
      ArgumentException exception = Should.Throw<ArgumentException>(() => SolutionReader.Read(empty));
      exception.Message.ShouldContain("contains no .slnx, .sln, or .csproj file");
    }
    finally
    {
      Directory.Delete(empty, true);
    }

    Should.Throw<ArgumentException>(() => SolutionReader.Resolve(Path.Combine(root, "readme.md")));
    Should.Throw<ArgumentException>(() => SolutionReader.Resolve(Path.Combine(root, "tests", "timewarp-muundo-tests", "fixtures")));
    Should.Throw<ArgumentException>(() => SolutionReader.Resolve(" "));
    await Task.CompletedTask;
  }

  public static async Task Project_Should_ReadItAndEveryProjectItReachesTransitively()
  {
    string fixture = Fixture("transitive");
    SolutionReadResult result = SolutionReader.Read(Path.Combine(fixture, "app", "app.csproj"));

    Names(result).ShouldBe(["app", "core", "gone", "lib"]);
    Node(result, "app").Parent.ShouldBe("app");
    Node(result, "lib").Parent.ShouldBe("lib");
    Node(result, "core").Parent.ShouldBe("core");
    Edge(result, "app", "lib").Kind.ShouldBe(ObservedEdgeKind.ProjectReference);
    Edge(result, "app", "lib").Evidence.File.ShouldBe("app/app.csproj");
    Edge(result, "lib", "core").Kind.ShouldBe(ObservedEdgeKind.ProjectReference);
    Edge(result, "lib", "gone").Kind.ShouldBe(ObservedEdgeKind.ProjectReference);
    result.Graph.Edges.Count.ShouldBe(3);

    MissingProject missing = result.MissingProjects.ShouldHaveSingleItem();
    missing.Path.ShouldBe("gone/gone.csproj");
    missing.SolutionFile.ShouldBe("lib/lib.csproj");
    missing.Line.ShouldBe(LineOf(fixture, "lib/lib.csproj", "Include=\"../gone/gone.csproj\""));
    result.UnlistedProjects.ShouldBeEmpty();

    ProjectSet projects = SolutionReader.ListProjects(Path.Combine(fixture, "app", "app.csproj"));
    projects.Kind.ShouldBe(ProjectSetKind.Project);
    projects.RootDirectory.ShouldBe(Path.GetFullPath(fixture));
    projects.Projects.Select(project => project.Name).ToArray().ShouldBe(["app", "lib", "core", "gone"]);
    await Task.CompletedTask;
  }

  public static async Task DirectoryWithNoSolution_Should_ReadEveryProjectAndNestByDirectory()
  {
    string fixture = Fixture("no-solution");
    SolutionReadResult result = SolutionReader.Read(fixture);

    Names(result).ShouldBe(["app", "app-tests", "lib"]);
    Node(result, "app").Parent.ShouldBe("source/app");
    Node(result, "lib").Parent.ShouldBe("source/lib");
    Node(result, "app-tests").Parent.ShouldBe("tests/app-tests");
    Edge(result, "app", "lib").Evidence.File.ShouldBe("source/app/app.csproj");
    Edge(result, "app-tests", "app").Evidence.File.ShouldBe("tests/app-tests/app-tests.csproj");
    result.MissingProjects.ShouldBeEmpty();
    result.UnlistedProjects.ShouldBeEmpty();

    ProjectSet projects = SolutionReader.ListProjects(fixture);
    projects.Kind.ShouldBe(ProjectSetKind.Directory);
    projects.Projects.Select(project => project.Path).ToArray()
      .ShouldBe(["source/app/app.csproj", "source/lib/lib.csproj", "tests/app-tests/app-tests.csproj"]);

    SolutionReadResult transitive = SolutionReader.Read(Fixture("transitive"));
    Names(transitive).ShouldBe(["app", "core", "gone", "lib", "other"]);
    transitive.MissingProjects.ShouldBeEmpty();
    await Task.CompletedTask;
  }

  public static async Task SolutionThatLeavesAProjectOut_Should_ListItAsUnlisted()
  {
    string fixture = Fixture("unlisted");
    SolutionReadResult result = SolutionReader.Read(Path.Combine(fixture, "unlisted.slnx"));

    Names(result).ShouldBe(["app"]);
    result.UnlistedProjects.ShouldBe(["extra/extra.csproj"]);
    SolutionReader.Read(fixture).UnlistedProjects.ShouldBe(["extra/extra.csproj"]);
    SolutionReader.Read(Path.Combine(Fixture("clean"), "clean.slnx")).UnlistedProjects.ShouldBeEmpty();
    await Task.CompletedTask;
  }

  public static async Task ClassicSolution_Should_ReadProjectsAndFolders()
  {
    string fixture = Fixture("sln");
    SolutionReadResult result = SolutionReader.Read(Path.Combine(fixture, "sln.sln"));

    Names(result).ShouldBe(["app", "lib"]);
    Node(result, "app").Parent.ShouldBe("source");
    Node(result, "lib").Parent.ShouldBeNull();
    Edge(result, "app", "lib").Kind.ShouldBe(ObservedEdgeKind.ProjectReference);
    result.UnlistedProjects.ShouldBeEmpty();
    SolutionReader.ListProjects(fixture).Kind.ShouldBe(ProjectSetKind.Solution);
    Names(SolutionReader.Read(fixture)).ShouldBe(["app", "lib"]);
    await Task.CompletedTask;
  }

  public static async Task UnconditionalLiteralRemoves_Should_CancelOnlyEarlierMatches()
  {
    string root = Directory.CreateTempSubdirectory("muundo-remove-").FullName;
    try
    {
      string project = Path.Combine(root, "app.csproj");
      File.WriteAllText(Path.Combine(root, "Directory.Build.props"), """
        <Project>
          <ItemGroup>
            <PackageReference Include="Shared" />
            <PackageReference Include="Shared" />
            <PackageReference Include="Again" />
          </ItemGroup>
        </Project>
        """);
      File.WriteAllText(Path.Combine(root, "extra.props"), """
        <Project>
          <ItemGroup>
            <PackageReference Remove="BeforeImport" />
            <PackageReference Remove="Again" />
            <PackageReference Include="Imported" />
          </ItemGroup>
        </Project>
        """);
      File.WriteAllText(project, """
        <Project>
          <ItemGroup>
            <PackageReference Include="BeforeImport" />
          </ItemGroup>
          <Import Project="extra.props" />
          <ItemGroup>
            <PackageReference Remove="Shared" />
            <PackageReference Remove="Imported" />
            <PackageReference Include="Again" />
            <PackageReference Include="Keep" />
            <PackageReference Remove="Keep" Condition="true" />
            <ProjectReference Include="missing.csproj" />
          </ItemGroup>
          <ItemGroup Condition="true">
            <PackageReference Remove="Again" />
          </ItemGroup>
        </Project>
        """);
      File.WriteAllText(Path.Combine(root, "Directory.Build.targets"), """
        <Project>
          <ItemGroup>
            <ProjectReference Remove="missing.csproj" />
          </ItemGroup>
        </Project>
        """);

      SolutionReadResult solutionReadResult = SolutionReader.Read(project);
      Names(solutionReadResult).ShouldBe(["Again", "Keep", "app"]);
      Edge(solutionReadResult, "app", "Again").Evidence.File.ShouldBe("app.csproj");
      solutionReadResult.MissingProjects.ShouldBeEmpty();
      solutionReadResult.UnresolvedProjectEdges.ShouldBeEmpty();
    }
    finally
    {
      Directory.Delete(root, true);
    }

    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionReader), nameof(SolutionReader.Resolve))]
  public static async Task Resolve_Should_PreferTheSolutionNamedAfterTheDirectory()
  {
    string root = Path.Combine(Path.GetTempPath(), "muundo-resolve-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(root);
    try
    {
      string preferred = Path.Combine(root, Path.GetFileName(root) + ".slnx");
      string other = Path.Combine(root, "other.slnx");
      File.WriteAllText(preferred, "<Solution />");
      File.WriteAllText(other, "<Solution />");
      SolutionReader.Resolve(root).ShouldBe(Path.GetFullPath(preferred));

      SolutionReader.ListProjects(root + Path.DirectorySeparatorChar).InputPath.ShouldBe(Path.GetFullPath(preferred));

      File.Delete(other);
      SolutionReader.Resolve(root).ShouldBe(Path.GetFullPath(preferred));
    }
    finally
    {
      Directory.Delete(root, true);
    }

    await Task.CompletedTask;
  }

  private static ObservedNode Node(SolutionReadResult result, string name)
  {
    return result.Graph.Nodes.Single(node => node.Name == name);
  }

  private static ObservedEdge Edge(SolutionReadResult result, string from, string to)
  {
    return result.Graph.Edges.Single(edge => edge.From == from && edge.To == to);
  }

  private static string[] Names(SolutionReadResult result)
  {
    return result.Graph.Nodes.Select(node => node.Name).ToArray();
  }

  private static string Fixture(string name)
  {
    return Path.Combine(RepoRoot(), "tests", "timewarp-muundo-tests", "fixtures", name);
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

  private static int LaterLine(string solutionDirectory, string relativeFile, string fragment)
  {
    string path = Path.Combine(solutionDirectory, relativeFile.Replace('/', Path.DirectorySeparatorChar));
    string[] lines = File.ReadAllLines(path);
    int found = 0;
    for (int index = 0; index < lines.Length; index++)
    {
      if (!lines[index].Contains(fragment, StringComparison.Ordinal)) continue;
      found++;
      if (found == 2) return index + 1;
    }

    throw new InvalidOperationException($"'{fragment}' was not found twice in {relativeFile}.");
  }
}
}
