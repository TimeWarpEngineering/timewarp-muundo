#region Purpose
// The projects one input names: a solution, a project and what it reaches, or a directory.
#endregion
#region Design
// SolutionReader and NamespaceReader start from the same ProjectSet. NamespaceReader reports
// additional projects it walks through MSBuild in ProjectsOutsideSet.
// Projects keep input order. Missing and unlisted projects are sorted by path so a second read matches.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// The projects <see cref="SolutionReader.ListProjects"/> resolved from one input.
/// </summary>
public sealed class ProjectSet
{
  private readonly Lazy<IReadOnlyList<string>> Unlisted;

  /// <summary>
  /// Creates a project set.
  /// </summary>
  /// <param name="kind">What the input was.</param>
  /// <param name="inputPath">The full path of the solution, project, or directory that was read.</param>
  /// <param name="rootDirectory">The full path paths and evidence are relative to.</param>
  /// <param name="projects">The projects, each once, including any that are missing on disk.</param>
  /// <param name="missingProjects">Projects named by the input that are not on disk.</param>
  /// <param name="unlistedProjects">Project files under a solution's directory that the solution does not name.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="inputPath"/> or <paramref name="rootDirectory"/> is null or empty.</exception>
  /// <exception cref="ArgumentNullException">Thrown when a list is null.</exception>
  internal ProjectSet
  (
    ProjectSetKind kind,
    string inputPath,
    string rootDirectory,
    IEnumerable<ProjectSetEntry> projects,
    IEnumerable<MissingProject> missingProjects,
    Func<IEnumerable<string>> unlistedProjects
  )
  {
    ArgumentException.ThrowIfNullOrEmpty(inputPath);
    ArgumentException.ThrowIfNullOrEmpty(rootDirectory);
    ArgumentNullException.ThrowIfNull(projects);
    ArgumentNullException.ThrowIfNull(missingProjects);
    ArgumentNullException.ThrowIfNull(unlistedProjects);
    Kind = kind;
    InputPath = inputPath;
    RootDirectory = rootDirectory;
    Projects = projects.ToArray();
    MissingProjects = missingProjects
      .OrderBy(project => project.Path, StringComparer.Ordinal)
      .ThenBy(project => project.Line)
      .DistinctBy(project => project.Path)
      .ToArray();
    Unlisted = new(() => unlistedProjects()
      .Select(path => path.Replace('\\', '/'))
      .Distinct(StringComparer.Ordinal)
      .Order(StringComparer.Ordinal)
      .ToArray());
  }

  /// <summary>What the input was.</summary>
  public ProjectSetKind Kind { get; }

  /// <summary>The full path of the solution, project, or directory that was read.</summary>
  public string InputPath { get; }

  /// <summary>
  /// The full path that project paths, evidence files, and folder parents are relative to:
  /// the solution's directory, the directory that was read, or for a project the deepest directory
  /// that holds every project it reaches.
  /// </summary>
  public string RootDirectory { get; }

  /// <summary>The projects, each once, in the order the input gave them. Includes missing projects.</summary>
  public IReadOnlyList<ProjectSetEntry> Projects { get; }

  /// <summary>Projects the input names that are not on disk, ordered by path.</summary>
  public IReadOnlyList<MissingProject> MissingProjects { get; }

  /// <summary>
  /// Discovered once on first access. Project files under the solution's directory that the solution does not name, relative to
  /// <see cref="RootDirectory"/> and in ordinal order. Empty unless <see cref="Kind"/> is <see cref="ProjectSetKind.Solution"/>.
  /// </summary>
  public IReadOnlyList<string> UnlistedProjects => Unlisted.Value;
}
