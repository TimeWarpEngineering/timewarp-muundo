#region Purpose
// The graph a solution read produced, plus projects, package kinds, and includes it could not finish,
// and project files on disk that the solution does not list.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// What <see cref="SolutionReader.Read"/> observed.
/// </summary>
public sealed class SolutionReadResult
{
  private readonly ProjectSet Projects;

  /// <summary>
  /// Creates a read result. The lists are ordered so a second read of the same files matches.
  /// </summary>
  /// <param name="graph">The observed graph.</param>
  /// <param name="projects">The project set used to build the graph.</param>
  /// <param name="unknownPackageKinds">Package references whose source-only-or-ordinary kind is unknown.</param>
  /// <param name="unresolvedReferences">Assembly names and includes whose node name contains <c>$(</c>.</param>
  /// <exception cref="ArgumentNullException">Thrown when a parameter is null.</exception>
  public SolutionReadResult
  (
    ObservedGraph graph,
    ProjectSet projects,
    IEnumerable<UnknownPackageKind> unknownPackageKinds,
    IEnumerable<UnresolvedReference> unresolvedReferences
  )
  {
    ArgumentNullException.ThrowIfNull(graph);
    ArgumentNullException.ThrowIfNull(projects);
    ArgumentNullException.ThrowIfNull(unknownPackageKinds);
    ArgumentNullException.ThrowIfNull(unresolvedReferences);
    Graph = graph;
    Projects = projects;
    UnknownPackageKinds = unknownPackageKinds
      .OrderBy(kind => kind.Project, StringComparer.Ordinal)
      .ThenBy(kind => kind.PackageId, StringComparer.Ordinal)
      .DistinctBy(kind => (kind.Project, kind.PackageId))
      .ToArray();
    UnresolvedReferences = unresolvedReferences
      .OrderBy(reference => reference.File, StringComparer.Ordinal)
      .ThenBy(reference => reference.Line)
      .ThenBy(reference => reference.Include, StringComparer.Ordinal)
      .ThenBy(reference => reference.Kind)
      .DistinctBy(reference => (reference.File, reference.Line, reference.Include, reference.Kind))
      .ToArray();
  }

  /// <summary>Projects that could not be read, ordered by project name then path.</summary>
  public IReadOnlyList<ProjectReadFailure> ProjectFailures { get; internal init; } = [];

  public IReadOnlyList<ObservedEdge> UnresolvedProjectEdges { get; internal init; } = [];

  /// <summary>The observed graph.</summary>
  public ObservedGraph Graph { get; }

  /// <summary>
  /// Projects the input names that are not on disk, ordered by path: a solution entry, or a
  /// <c>ProjectReference</c> a project read reached.
  /// </summary>
  public IReadOnlyList<MissingProject> MissingProjects => Projects.MissingProjects;

  /// <summary>Package references whose kind is unknown, ordered by project then package id.</summary>
  public IReadOnlyList<UnknownPackageKind> UnknownPackageKinds { get; }

  /// <summary>Assembly names and includes whose node name contains <c>$(</c>, ordered by file, then line, then include.</summary>
  public IReadOnlyList<UnresolvedReference> UnresolvedReferences { get; }

  /// <summary>
  /// Project files under the solution's directory that the solution does not name, relative to that
  /// directory and in ordinal order. The same skip rule as a directory read applies. Always empty when
  /// the input was a project or a directory with no solution.
  /// </summary>
  public IReadOnlyList<string> UnlistedProjects => Projects.UnlistedProjects;
}
