#region Purpose
// Draws the observed package diagram of a repository's root .slnx for DevTools Diagrams.
#endregion

#region Design
// Ported from the reader timewarp-dev-tools deleted at RFC 017 (rule 1A, Diagrams option 2E): the
// platform references no domain, so Muundo ships this provider. The kind keeps the old slug and title
// so entry ids stay stable, and order 0 so the overview leads the sidebar.
// SolutionReader.Read parses the solution and project files (and obj/project.assets.json when it is
// there); it does not restore or build. Package nodes are left out so the drawing shows the projects.
// Elements maps each project node id to its project file, so a click copies
// `source/app/app.csproj:1 — app`. A missing project is a warning and an unresolved project reference is info.
// An unreadable project produces a warning on the .slnx at line 0 and the drawing still renders.
// The Diagrams source pane shows the .slnx and highlights a diagnostic's line in it, so a diagnostic
// declared in the .slnx keeps that line, and one declared in another file (a ProjectReference in a
// project, an include in Directory.Build.props) sits on the .slnx at line 0 with the declaring file
// and line in its message, as the deleted reader did (Muundo reports those paths relative to the
// solution's directory). A read or draw failure is an error with no Svg, so the catalog keeps the
// last good drawing and its elements; the reader never throws for a solution it cannot read.
#endregion

namespace TimeWarp.Muundo.DevTools;

public sealed class ObservedPackageReader : ISolutionDiagramReader
{
  public const string Name = "Observed packages";

  public static readonly DiagramKind ObservedPackageDiagramKind = new("observed-package", "Observed Package Diagram", 0);

  public DiagramKind DiagramKind => ObservedPackageDiagramKind;

  public IEnumerable<ModelReading> Read(SolutionFile solutionFile)
  {
    ArgumentNullException.ThrowIfNull(solutionFile);
    return [ReadOne(solutionFile)];
  }

  private static ModelReading ReadOne(SolutionFile solutionFile)
  {
    try
    {
      SolutionReadResult solutionReadResult = SolutionReader.Read(solutionFile.FilePath);
      RenderResult renderResult = ObservedPackageDiagram.Render
      (
        solutionReadResult.Graph,
        new PackageDiagramOptions { OmitPackageNodes = true }
      );
      string solutionDirectory = Path.GetDirectoryName(solutionFile.FilePath) ?? solutionFile.RepositoryRoot;
      ImmutableArray<DiagramDiagnostic> diagnostics =
      [
        .. solutionReadResult.MissingProjects.Select
        (
          missingProject => Diagnostic
          (
            DiagramDiagnostic.Warning,
            $"Missing project: {missingProject.Path}",
            solutionFile,
            Path.Combine(solutionDirectory, missingProject.SolutionFile),
            missingProject.Line
          )
        ),
        .. solutionReadResult.ProjectFailures.Select
        (
          projectReadFailure => DiagramDiagnostic.Warning
          (
            $"Unreadable project: {projectReadFailure.Path} — {string.Join(", ", projectReadFailure.Diagnostics)}",
            solutionFile.RelativePath,
            0
          )
        ),
        .. solutionReadResult.UnresolvedReferences
          .Where(unresolvedReference => unresolvedReference.Kind == UnresolvedReferenceKind.Project)
          .Select
          (
            unresolvedReference => Diagnostic
            (
              DiagramDiagnostic.Info,
              $"Unresolved reference: {unresolvedReference.Include}",
              solutionFile,
              Path.Combine(solutionDirectory, unresolvedReference.File),
              unresolvedReference.Line
            )
          ),
      ];
      return new ModelReading(ObservedPackageDiagramKind, Name, 1, renderResult.Svg, null, diagnostics, Elements(solutionFile));
    }
    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException or FormatException or System.Xml.XmlException or PeleException)
    {
      return new ModelReading
      (
        ObservedPackageDiagramKind,
        Name,
        1,
        null,
        null,
        [DiagramDiagnostic.Error($"Muundo could not read the solution: {exception.Message}", solutionFile.RelativePath, 0)],
        ImmutableDictionary<string, string>.Empty
      );
    }
  }

  private static DiagramDiagnostic Diagnostic
  (
    Func<string, string, int, DiagramDiagnostic> create,
    string message,
    SolutionFile solutionFile,
    string declaringPath,
    int line
  )
  {
    string fullDeclaringPath = Path.GetFullPath(declaringPath);
    if (string.Equals(fullDeclaringPath, Path.GetFullPath(solutionFile.FilePath), StringComparison.Ordinal))
    {
      return create(message, solutionFile.RelativePath, line);
    }

    return create($"{message} (declared at {solutionFile.RelativePathOf(fullDeclaringPath)}:{line})", solutionFile.RelativePath, 0);
  }

  private static ImmutableDictionary<string, string> Elements(SolutionFile solutionFile)
  {
    ImmutableDictionary<string, string>.Builder elementsBuilder = ImmutableDictionary.CreateBuilder<string, string>(StringComparer.Ordinal);
    foreach (string projectPath in solutionFile.ProjectPaths)
    {
      string projectName = Path.GetFileNameWithoutExtension(projectPath);
      elementsBuilder[$"project:{projectName}"] = DiagramReferences.Format(solutionFile.RelativePathOf(projectPath), 1, projectName);
    }

    return elementsBuilder.ToImmutable();
  }
}
