#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo-dev-tools/timewarp-muundo-dev-tools.csproj

#region Purpose
// ObservedPackageReader.Read against the reader fixture solutions, a malformed .slnx, and the host extension.
#endregion
#region Design
// The fixtures are the timewarp-muundo-tests solutions: clean (app and lib), missing (app plus a
// listed project that is not on disk), unresolved ($(...) includes), and duplicate-name (two app
// projects, which fails the read). SolutionFile's repository root is this repository, so the
// references the reader builds are repository-relative, as in a DevTools host.
// A malformed .slnx is written to a temp directory, so no broken solution is committed.
// A block namespace, not a file-scoped one: the runfile's top-level return has to sit above the
// namespace, and a file-scoped namespace cannot follow other members.
#endregion

#if !JARIBU_MULTI
return await TimeWarp.Jaribu.TestRunner.RunAllTests();
#endif

namespace ObservedPackageReader_
{

[TestTag("DevTools")]
public class Read_Given_
{
  private const string FixtureDirectory = "tests/timewarp-muundo-tests/fixtures";

  [ModuleInitializer]
  internal static void Register() => RegisterTests<Read_Given_>();

  [Proves(typeof(ObservedPackageReader), nameof(ObservedPackageReader.DiagramKind))]
  public static async Task Reader_Should_KeepTheObservedPackageKind()
  {
    ObservedPackageReader observedPackageReader = new();

    observedPackageReader.DiagramKind.ShouldBe(new DiagramKind("observed-package", "Observed Package Diagram", 0));
    observedPackageReader.DiagramKind.ShouldBe(ObservedPackageReader.ObservedPackageDiagramKind);
    await Task.CompletedTask;
  }

  [Proves(typeof(ObservedPackageReader), nameof(ObservedPackageReader.Read))]
  public static async Task MalformedProject_Should_WarnAndDrawTheOtherProject()
  {
    string root = Directory.CreateTempSubdirectory("muundo-draw-").FullName;
    try
    {
      string solution = Path.Combine(root, "sample.slnx");
      string broken = Path.Combine(root, "broken.csproj");
      string healthy = Path.Combine(root, "healthy.csproj");
      await File.WriteAllTextAsync(solution, """
        <Solution><Project Path="broken.csproj" /><Project Path="healthy.csproj" /></Solution>
        """);
      await File.WriteAllTextAsync(broken, "<Project>");
      await File.WriteAllTextAsync(healthy, "<Project />");
      SolutionFile solutionFile = new(root, solution, [broken, healthy]);

      ModelReading modelReading = new ObservedPackageReader().Read(solutionFile).ShouldHaveSingleItem();

      modelReading.Svg.ShouldNotBeNull().ShouldContain("healthy");
      modelReading.Elements.Keys.ShouldContain("project:healthy");
      DiagramDiagnostic warningDiagramDiagnostic = modelReading.Diagnostics.ShouldHaveSingleItem();
      warningDiagramDiagnostic.DiagramDiagnosticSeverity.ShouldBe(DiagramDiagnosticSeverity.Warning);
      warningDiagramDiagnostic.Message.ShouldContain("broken.csproj");
    }
    finally
    {
      Directory.Delete(root, recursive: true);
    }
  }

  [Proves(typeof(ObservedPackageReader), nameof(ObservedPackageReader.Read))]
  public static async Task CleanSolution_Should_DrawOneReadingWithProjectElements()
  {
    SolutionFile solutionFile = Solution("clean", "app/app.csproj", "lib/lib.csproj");

    ModelReading modelReading = new ObservedPackageReader().Read(solutionFile).ShouldHaveSingleItem();

    modelReading.DiagramKind.ShouldBe(ObservedPackageReader.ObservedPackageDiagramKind);
    modelReading.Name.ShouldBe("Observed packages");
    modelReading.Line.ShouldBe(1);
    modelReading.Svg.ShouldNotBeNull();
    modelReading.Svg.ShouldStartWith("<svg");
    modelReading.Svg.ShouldNotContain("Shouldly");
    modelReading.Mermaid.ShouldBeNull();
    modelReading.Diagnostics.ShouldBeEmpty();
    modelReading.Elements.Count.ShouldBe(2);
    modelReading.Elements["project:app"].ShouldBe($"{FixtureDirectory}/clean/app/app.csproj:1 — app");
    modelReading.Elements["project:lib"].ShouldBe($"{FixtureDirectory}/clean/lib/lib.csproj:1 — lib");
    await Task.CompletedTask;
  }

  [Proves(typeof(ObservedPackageReader), nameof(ObservedPackageReader.Read))]
  public static async Task ProjectWithSpace_Should_MapItsSvgIdToTheProjectFile()
  {
    string root = Path.Combine(Path.GetTempPath(), "muundo-dev-tools-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(root);
    try
    {
      string solutionPath = Path.Combine(root, "demo.slnx");
      string projectPath = Path.Combine(root, "My App.csproj");
      await File.WriteAllTextAsync(solutionPath, """<Solution><Project Path="My App.csproj" /></Solution>""");
      await File.WriteAllTextAsync(projectPath, "<Project />");
      SolutionFile solutionFile = new(root, solutionPath, [projectPath]);

      ModelReading modelReading = new ObservedPackageReader().Read(solutionFile).ShouldHaveSingleItem();

      string id = modelReading.Elements.Keys.ShouldHaveSingleItem();
      id.ShouldBe("project:My App");
      modelReading.Svg.ShouldNotBeNull().ShouldContain($"data-id=\"{id}\"");
      modelReading.Elements[id].ShouldBe("My App.csproj:1 — My App");
    }
    finally
    {
      Directory.Delete(root, recursive: true);
    }
  }

  [Proves(typeof(ObservedPackageReader), nameof(ObservedPackageReader.Read))]
  public static async Task MissingProject_Should_BeAWarningAtItsSolutionLine()
  {
    SolutionFile solutionFile = Solution("missing", "app/app.csproj");

    ModelReading modelReading = new ObservedPackageReader().Read(solutionFile).ShouldHaveSingleItem();

    modelReading.Svg.ShouldNotBeNull();
    modelReading.Elements.Keys.ShouldBe(["project:app"]);
    DiagramDiagnostic warningDiagramDiagnostic = modelReading.Diagnostics.ShouldHaveSingleItem();
    warningDiagramDiagnostic.DiagramDiagnosticSeverity.ShouldBe(DiagramDiagnosticSeverity.Warning);
    warningDiagramDiagnostic.Message.ShouldBe("Missing project: gone/gone.csproj");
    warningDiagramDiagnostic.RelativePath.ShouldBe($"{FixtureDirectory}/missing/missing.slnx");
    warningDiagramDiagnostic.Line.ShouldBe(LineOf(solutionFile.FilePath, "gone/gone.csproj"));
    await Task.CompletedTask;
  }

  [Proves(typeof(ObservedPackageReader), nameof(ObservedPackageReader.Read))]
  public static async Task UnresolvedReferences_Should_ReportOnlyTheProjectWithItsDeclaringLine()
  {
    SolutionFile solutionFile = Solution("unresolved", "app/app.csproj", "lib/lib.csproj");
    string fixture = Path.GetDirectoryName(solutionFile.FilePath)!;

    ModelReading modelReading = new ObservedPackageReader().Read(solutionFile).ShouldHaveSingleItem();

    modelReading.Svg.ShouldNotBeNull();
    modelReading.Diagnostics.ShouldAllBe(diagnostic => diagnostic.DiagramDiagnosticSeverity == DiagramDiagnosticSeverity.Info);
    modelReading.Diagnostics.ShouldAllBe(diagnostic => diagnostic.Line == 0);
    modelReading.Diagnostics.Select(diagnostic => diagnostic.Reference).ToArray().ShouldBe
    ([
      $"{FixtureDirectory}/unresolved/unresolved.slnx — Unresolved reference: $(DevToolsProject) (declared at {FixtureDirectory}/unresolved/app/app.csproj:{LineOf(Path.Combine(fixture, "app", "app.csproj"), "$(DevToolsProject)")})",
    ]);
    await Task.CompletedTask;
  }

  [Proves(typeof(ObservedPackageReader), nameof(ObservedPackageReader.Read))]
  public static async Task DuplicateProjectName_Should_BeAnErrorWithNoSvg()
  {
    SolutionFile solutionFile = Solution("duplicate-name", "one/app/app.csproj", "two/app/app.csproj");

    ModelReading modelReading = new ObservedPackageReader().Read(solutionFile).ShouldHaveSingleItem();

    modelReading.DiagramKind.ShouldBe(ObservedPackageReader.ObservedPackageDiagramKind);
    modelReading.Name.ShouldBe("Observed packages");
    modelReading.Svg.ShouldBeNull();
    modelReading.Elements.ShouldBeEmpty();
    DiagramDiagnostic errorDiagramDiagnostic = modelReading.Diagnostics.ShouldHaveSingleItem();
    errorDiagramDiagnostic.IsError.ShouldBeTrue();
    errorDiagramDiagnostic.Message.ShouldStartWith("Muundo could not read the solution: ");
    errorDiagramDiagnostic.RelativePath.ShouldBe($"{FixtureDirectory}/duplicate-name/duplicate-name.slnx");
    errorDiagramDiagnostic.Line.ShouldBe(0);
    await Task.CompletedTask;
  }

  [Proves(typeof(ObservedPackageReader), nameof(ObservedPackageReader.Read))]
  public static async Task MalformedSolution_Should_BeAnErrorWithNoSvg()
  {
    string root = Path.Combine(Path.GetTempPath(), "muundo-dev-tools-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(root);
    try
    {
      string solutionPath = Path.Combine(root, "broken.slnx");
      await File.WriteAllTextAsync(solutionPath, "<Solution>\n  <Project Path=\"app/app.csproj\"\n");
      SolutionFile solutionFile = new(root, solutionPath, []);

      ModelReading modelReading = new ObservedPackageReader().Read(solutionFile).ShouldHaveSingleItem();

      modelReading.Svg.ShouldBeNull();
      DiagramDiagnostic errorDiagramDiagnostic = modelReading.Diagnostics.ShouldHaveSingleItem();
      errorDiagramDiagnostic.IsError.ShouldBeTrue();
      errorDiagramDiagnostic.Reference.ShouldStartWith("broken.slnx — Muundo could not read the solution: ");
    }
    finally
    {
      Directory.Delete(root, recursive: true);
    }
  }

  [Proves(typeof(MuundoDiagramsServiceCollectionExtensions), nameof(MuundoDiagramsServiceCollectionExtensions.AddMuundoDiagrams))]
  public static async Task AddMuundoDiagrams_Should_RegisterTheReaderOnce()
  {
    ServiceCollection serviceCollection = new();

    serviceCollection.AddMuundoDiagrams().ShouldBeSameAs(serviceCollection);
    serviceCollection.AddMuundoDiagrams();

    using ServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();
    serviceProvider.GetServices<ISolutionDiagramReader>().ShouldHaveSingleItem().ShouldBeOfType<ObservedPackageReader>();
    await Task.CompletedTask;
  }

  private static SolutionFile Solution(string name, params string[] projects)
  {
    string root = RepoRoot();
    string fixture = Path.Combine(root, "tests", "timewarp-muundo-tests", "fixtures", name);
    return new SolutionFile
    (
      root,
      Path.Combine(fixture, name + ".slnx"),
      projects.Select(project => Path.Combine(fixture, project))
    );
  }

  private static int LineOf(string path, string marker)
  {
    string[] lines = File.ReadAllLines(path);
    for (int index = 0; index < lines.Length; index++)
    {
      if (lines[index].Contains(marker, StringComparison.Ordinal)) return index + 1;
    }

    throw new InvalidOperationException($"'{marker}' was not found in '{path}'.");
  }

  private static string RepoRoot()
  {
    DirectoryInfo? directoryInfo = new(Directory.GetCurrentDirectory());
    while (directoryInfo is not null)
    {
      if (File.Exists(Path.Combine(directoryInfo.FullName, "timewarp-muundo.slnx")))
      {
        return directoryInfo.FullName;
      }

      directoryInfo = directoryInfo.Parent;
    }

    throw new InvalidOperationException("Repository root was not found from the working directory.");
  }
}

}
