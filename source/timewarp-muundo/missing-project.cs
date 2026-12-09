#region Purpose
// A project the solution names, or a project read reaches, whose file is not on disk.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// A project named by the solution, or reached through a <c>ProjectReference</c>, whose file is not on disk.
/// </summary>
public sealed record MissingProject
{
  /// <summary>
  /// Creates a missing-project report.
  /// </summary>
  /// <param name="path">The project path as written in the solution, or relative to the read root for a reference, with <c>/</c> separators.</param>
  /// <param name="solutionFile">The file that names the project, relative to the read root: the solution, or the file declaring the <c>ProjectReference</c>.</param>
  /// <param name="line">The 1-based line of the element in <paramref name="solutionFile"/> that names the project.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="path"/> or <paramref name="solutionFile"/> is null or empty.</exception>
  /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="line"/> is below 1.</exception>
  public MissingProject(string path, string solutionFile, int line)
  {
    ArgumentException.ThrowIfNullOrEmpty(path);
    ArgumentException.ThrowIfNullOrEmpty(solutionFile);
    if (line < 1)
    {
      throw new ArgumentOutOfRangeException(nameof(line), line, "Solution line is 1-based.");
    }

    Path = path.Replace('\\', '/');
    SolutionFile = solutionFile.Replace('\\', '/');
    Line = line;
  }

  /// <summary>The project path as written in the solution.</summary>
  public string Path { get; }

  /// <summary>The file that names <see cref="Path"/>: the solution, or the file declaring the <c>ProjectReference</c>.</summary>
  public string SolutionFile { get; }

  /// <summary>The 1-based line of the element that names the project.</summary>
  public int Line { get; }
}
