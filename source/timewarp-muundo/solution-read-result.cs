#region Purpose
// The graph a solution read produced, plus projects and package kinds it could not finish.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// What <see cref="SolutionReader.Read"/> observed.
/// </summary>
public sealed class SolutionReadResult
{
  /// <summary>
  /// Creates a read result. The lists are ordered so a second read of the same files matches.
  /// </summary>
  /// <param name="graph">The observed graph.</param>
  /// <param name="missingProjects">Projects the solution names that are not on disk.</param>
  /// <param name="unknownPackageKinds">Package references whose source-only-or-ordinary kind is unknown.</param>
  /// <exception cref="ArgumentNullException">Thrown when a parameter is null.</exception>
  public SolutionReadResult
  (
    ObservedGraph graph,
    IEnumerable<MissingProject> missingProjects,
    IEnumerable<UnknownPackageKind> unknownPackageKinds
  )
  {
    ArgumentNullException.ThrowIfNull(graph);
    ArgumentNullException.ThrowIfNull(missingProjects);
    ArgumentNullException.ThrowIfNull(unknownPackageKinds);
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
  }

  /// <summary>The observed graph.</summary>
  public ObservedGraph Graph { get; }

  /// <summary>Projects the solution names that are not on disk, ordered by path.</summary>
  public IReadOnlyList<MissingProject> MissingProjects { get; }

  /// <summary>Package references whose kind is unknown, ordered by project then package id.</summary>
  public IReadOnlyList<UnknownPackageKind> UnknownPackageKinds { get; }
}
