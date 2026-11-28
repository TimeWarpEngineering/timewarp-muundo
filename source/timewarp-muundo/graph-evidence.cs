#region Purpose
// The file and line that declare one observed edge.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// The file and line that declare an <see cref="ObservedEdge"/>.
/// </summary>
public readonly record struct GraphEvidence
{
  /// <summary>
  /// Creates evidence for one edge.
  /// </summary>
  /// <param name="file">Path of the declaring file, relative to the solution directory.</param>
  /// <param name="line">1-based line of the declaring element.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="file"/> is null or empty.</exception>
  /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="line"/> is below 1.</exception>
  public GraphEvidence(string file, int line)
  {
    ArgumentException.ThrowIfNullOrEmpty(file);
    if (line < 1)
    {
      throw new ArgumentOutOfRangeException(nameof(line), line, "Evidence line is 1-based.");
    }

    File = file.Replace('\\', '/');
    Line = line;
  }

  /// <summary>The declaring file, relative to the solution directory, with <c>/</c> separators.</summary>
  public string File { get; }

  /// <summary>The 1-based line of the declaring element.</summary>
  public int Line { get; }
}
