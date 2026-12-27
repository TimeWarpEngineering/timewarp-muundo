#region Purpose
// A project the namespace reader could not load or that compiled with errors.
#endregion

namespace TimeWarp.Muundo.Roslyn;

/// <summary>
/// A project that failed to load or compiled with errors. The read still includes every other project.
/// </summary>
public sealed record ProjectReadFailure
{
  /// <summary>
  /// Creates a failure report.
  /// </summary>
  /// <param name="project">The project file name without its extension.</param>
  /// <param name="path">The project path relative to the solution directory.</param>
  /// <param name="diagnostics">Load or compile diagnostics. Empty strings are dropped.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="project"/> or <paramref name="path"/> is null or empty.</exception>
  /// <exception cref="ArgumentNullException">Thrown when <paramref name="diagnostics"/> is null.</exception>
  public ProjectReadFailure(string project, string path, IEnumerable<string> diagnostics)
    : this(project, path, diagnostics, [])
  {
  }

  internal ProjectReadFailure(string project, string path, IEnumerable<string> diagnostics, IEnumerable<string> loadMessages)
  {
    ArgumentException.ThrowIfNullOrEmpty(project);
    ArgumentException.ThrowIfNullOrEmpty(path);
    ArgumentNullException.ThrowIfNull(diagnostics);
    Project = project;
    Path = path.Replace('\\', '/');
    Diagnostics = loadMessages.Order(StringComparer.Ordinal)
      .Concat(diagnostics.Order(StringComparer.Ordinal))
      .Where(diagnostic => !string.IsNullOrEmpty(diagnostic))
      .Distinct(StringComparer.Ordinal)
      .ToArray();
  }

  /// <summary>The project file name without its extension.</summary>
  public string Project { get; }

  /// <summary>The project path relative to the solution directory, with <c>/</c> separators.</summary>
  public string Path { get; }

  /// <summary>Load messages precede compiler diagnostics, each group in ordinal order.</summary>
  public IReadOnlyList<string> Diagnostics { get; }
}
