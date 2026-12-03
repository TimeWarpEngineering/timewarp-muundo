#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo/timewarp-muundo.csproj
#:project $(SourceDirectory)timewarp-muundo-pele/timewarp-muundo-pele.csproj

#region Purpose
// SVG snapshots of the task 001 fixture solutions, plus a violation and a package-free drawing.
#endregion
#region Design
// The same committed-file check as Ramani's class snapshots: the SVG is compared with
// snapshots/<name>.verified.svg, and a mismatch writes <name>.received.svg (git-ignored by
// *.received.*). Line endings are normalized to \n. The task 001 fixtures that SolutionReader
// can read are clean, duplicate-path, missing, props, source-package, twice, and unresolved.
// duplicate-name throws and has no drawing.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace ObservedPackageDiagram_
{

[TestTag("Pele")]
public class Render_Given_
{
  private const string SnapshotDirectory = "tests/timewarp-muundo-pele-tests/snapshots";

  [ModuleInitializer]
  internal static void Register() => RegisterTests<Render_Given_>();

  [Proves(typeof(ObservedPackageDiagram), nameof(ObservedPackageDiagram.Render))]
  public static async Task Clean_Should_MatchTheSnapshot() => await MatchFixture("clean");

  [Proves(typeof(ObservedPackageDiagram), nameof(ObservedPackageDiagram.Render))]
  public static async Task DuplicatePath_Should_MatchTheSnapshot() => await MatchFixture("duplicate-path");

  [Proves(typeof(ObservedPackageDiagram), nameof(ObservedPackageDiagram.Render))]
  public static async Task Missing_Should_MatchTheSnapshot() => await MatchFixture("missing");

  [Proves(typeof(ObservedPackageDiagram), nameof(ObservedPackageDiagram.Render))]
  public static async Task Props_Should_MatchTheSnapshot() => await MatchFixture("props");

  [Proves(typeof(ObservedPackageDiagram), nameof(ObservedPackageDiagram.Render))]
  public static async Task SourcePackage_Should_MatchTheSnapshot() => await MatchFixture("source-package");

  [Proves(typeof(ObservedPackageDiagram), nameof(ObservedPackageDiagram.Render))]
  public static async Task Twice_Should_MatchTheSnapshot() => await MatchFixture("twice");

  [Proves(typeof(ObservedPackageDiagram), nameof(ObservedPackageDiagram.Render))]
  public static async Task Unresolved_Should_MatchTheSnapshot() => await MatchFixture("unresolved");

  [Proves(typeof(ObservedPackageDiagram), nameof(ObservedPackageDiagram.Render))]
  public static async Task CleanViolation_Should_MarkTheProjectEdge()
  {
    ObservedGraph graph = ReadFixture("clean");
    string svg = ObservedPackageDiagram.Render(graph, [new ObservedNamePair("app", "lib")]).Svg;
    await Match(svg + "\n", "clean-violation");
  }

  [Proves(typeof(ObservedPackageDiagram), nameof(ObservedPackageDiagram.Render))]
  public static async Task CleanWithoutPackages_Should_LeaveShouldlyOut()
  {
    ObservedGraph graph = ReadFixture("clean");
    string svg = ObservedPackageDiagram.Render
    (
      graph,
      new PackageDiagramOptions { OmitPackageNodes = true }
    ).Svg;
    await Match(svg + "\n", "clean-without-packages");
  }

  private static async Task MatchFixture(string name)
  {
    string svg = ObservedPackageDiagram.Render(ReadFixture(name)).Svg;
    await Match(svg + "\n", name);
  }

  private static ObservedGraph ReadFixture(string name)
  {
    string fixture = Path.Combine(RepoRoot(), "tests", "timewarp-muundo-tests", "fixtures", name);
    return SolutionReader.Read(Path.Combine(fixture, name + ".slnx")).Graph;
  }

  private static async Task Match(string received, string name)
  {
    string directory = Path.Combine(RepoRoot(), SnapshotDirectory);
    string verifiedPath = Path.Combine(directory, name + ".verified.svg");
    string receivedPath = Path.Combine(directory, name + ".received.svg");
    received = received.Replace("\r\n", "\n", StringComparison.Ordinal);
    string verified = File.Exists(verifiedPath)
      ? (await File.ReadAllTextAsync(verifiedPath)).Replace("\r\n", "\n", StringComparison.Ordinal)
      : "";

    if (received != verified)
    {
      Directory.CreateDirectory(directory);
      await File.WriteAllTextAsync(receivedPath, received);
    }
    else if (File.Exists(receivedPath))
    {
      File.Delete(receivedPath);
    }

    received.ShouldBe(verified, $"Output differs from the snapshot. Review {receivedPath} and copy it over {verifiedPath} to accept.");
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
