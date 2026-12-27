#region Purpose
// The namespace graph and the projects that failed to load or compile.
#endregion

namespace TimeWarp.Muundo.Roslyn;

/// <summary>
/// What <see cref="NamespaceReader.Read"/> observed.
/// </summary>
public sealed class NamespaceReadResult
{
  /// <summary>
  /// Creates a read result. Failures are ordered by project name, then path.
  /// </summary>
  /// <param name="graph">The observed namespace graph.</param>
  /// <param name="projectFailures">Projects that failed to load or compiled with errors.</param>
  /// <exception cref="ArgumentNullException">Thrown when a parameter is null.</exception>
  public NamespaceReadResult(ObservedGraph graph, IEnumerable<ProjectReadFailure> projectFailures)
  {
    ArgumentNullException.ThrowIfNull(graph);
    ArgumentNullException.ThrowIfNull(projectFailures);
    Graph = graph;
    ProjectFailures = projectFailures
      .OrderBy(failure => failure.Project, StringComparer.Ordinal)
      .ThenBy(failure => failure.Path, StringComparer.Ordinal)
      .ToArray();
  }

  /// <summary>Workspace warnings and MSBuild messages for projects that compiled without errors, in ordinal order.</summary>
  public IReadOnlyList<string> LoadMessages { get; internal init; } = [];

  public IReadOnlyList<string> ProjectsOutsideSet { get; internal init; } = [];

  /// <summary>The observed graph. Namespace nodes carry the projects that declare them.</summary>
  public ObservedGraph Graph { get; }

  /// <summary>Projects that failed to load or compiled with errors, ordered by project name.</summary>
  public IReadOnlyList<ProjectReadFailure> ProjectFailures { get; }
}
