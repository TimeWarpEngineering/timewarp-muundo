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
  /// <summary>
  /// Creates a read result with no unlisted projects. The lists are ordered so a second read of the same files matches.
  /// </summary>
  /// <param name="graph">The observed graph.</param>
  /// <param name="missingProjects">Projects the input names that are not on disk.</param>
  /// <param name="unknownPackageKinds">Package references whose source-only-or-ordinary kind is unknown.</param>
  /// <param name="unresolvedReferences">Includes whose node name contains <c>$(</c>.</param>
  /// <exception cref="ArgumentNullException">Thrown when a parameter is null.</exception>
  public SolutionReadResult
  (
    ObservedGraph graph,
    IEnumerable<MissingProject> missingProjects,
    IEnumerable<UnknownPackageKind> unknownPackageKinds,
    IEnumerable<UnresolvedReference> unresolvedReferences
  )
    : this(graph, missingProjects, unknownPackageKinds, unresolvedReferences, [])
  {
  }

  /// <summary>
  /// Creates a read result. The lists are ordered so a second read of the same files matches.
  /// </summary>
  /// <param name="graph">The observed graph.</param>
  /// <param name="missingProjects">Projects the input names that are not on disk.</param>
  /// <param name="unknownPackageKinds">Package references whose source-only-or-ordinary kind is unknown.</param>
  /// <param name="unresolvedReferences">Includes whose node name contains <c>$(</c>.</param>
  /// <param name="unlistedProjects">Project files under the solution's directory that the solution does not name.</param>
  /// <exception cref="ArgumentNullException">Thrown when a parameter is null.</exception>
  public SolutionReadResult
  (
    ObservedGraph graph,
    IEnumerable<MissingProject> missingProjects,
    IEnumerable<UnknownPackageKind> unknownPackageKinds,
    IEnumerable<UnresolvedReference> unresolvedReferences,
    IEnumerable<string> unlistedProjects
  )
  {
    ArgumentNullException.ThrowIfNull(graph);
    ArgumentNullException.ThrowIfNull(missingProjects);
    ArgumentNullException.ThrowIfNull(unknownPackageKinds);
    ArgumentNullException.ThrowIfNull(unresolvedReferences);
    ArgumentNullException.ThrowIfNull(unlistedProjects);
    UnlistedProjects = unlistedProjects
      .Select(path => path.Replace('\\', '/'))
      .Distinct(StringComparer.Ordinal)
      .Order(StringComparer.Ordinal)
      .ToArray();
    Graph = graph;
    MissingProjects = missingProjects
      .OrderBy(project => project.Path, StringComparer.Ordinal)
      .ThenBy(project => project.Line)
      .DistinctBy(project => project.Path)
      .ToArray();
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
  public IReadOnlyList<MissingProject> MissingProjects { get; }

  /// <summary>Package references whose kind is unknown, ordered by project then package id.</summary>
  public IReadOnlyList<UnknownPackageKind> UnknownPackageKinds { get; }

  /// <summary>Includes whose node name contains <c>$(</c>, ordered by file, then line, then include.</summary>
  public IReadOnlyList<UnresolvedReference> UnresolvedReferences { get; }

  /// <summary>
  /// Project files under the solution's directory that the solution does not name, relative to that
  /// directory and in ordinal order. The same skip rule as a directory read applies. Always empty when
  /// the input was a project or a directory with no solution.
  /// </summary>
  public IReadOnlyList<string> UnlistedProjects { get; }
}
