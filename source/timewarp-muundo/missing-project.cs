#region Purpose
// A project the solution names whose file is not on disk.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// A project named by the solution whose file is not on disk.
/// </summary>
public sealed record MissingProject
{
  /// <summary>
  /// Creates a missing-project report.
  /// </summary>
  /// <param name="path">The project path as written in the solution, with <c>/</c> separators.</param>
  /// <param name="solutionFile">The solution file, relative to the solution directory.</param>
  /// <param name="line">The 1-based line of the project element in <paramref name="solutionFile"/>.</param>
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

  /// <summary>The solution file that names <see cref="Path"/>.</summary>
  public string SolutionFile { get; }

  /// <summary>The 1-based line of the project element.</summary>
  public int Line { get; }
}
