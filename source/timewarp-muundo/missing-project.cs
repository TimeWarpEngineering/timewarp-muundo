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
  /// <param name="file">The file that names the project, relative to the read root: the solution, or the file declaring the <c>ProjectReference</c>.</param>
  /// <param name="line">The 1-based line of the declaration in <paramref name="file"/> that names the project.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="path"/> or <paramref name="file"/> is null or empty.</exception>
  /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="line"/> is below 1.</exception>
  public MissingProject(string path, string file, int line)
  {
    ArgumentException.ThrowIfNullOrEmpty(path);
    ArgumentException.ThrowIfNullOrEmpty(file);
    if (line < 1)
    {
      throw new ArgumentOutOfRangeException(nameof(line), line, "File line is 1-based.");
    }

    Path = path.Replace('\\', '/');
    File = file.Replace('\\', '/');
    Line = line;
  }

  /// <summary>The solution entry path or the referenced project path relative to the read root.</summary>
  public string Path { get; }

  /// <summary>The file that names <see cref="Path"/>: the solution, or the file declaring the <c>ProjectReference</c>.</summary>
  public string File { get; }

  /// <summary>The 1-based line of the declaration that names the project.</summary>
  public int Line { get; }
}
