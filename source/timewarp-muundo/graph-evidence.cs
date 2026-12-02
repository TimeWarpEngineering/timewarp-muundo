#region Purpose
// The file, line, and symbols that support one observed edge.
#endregion
#region Design
// Project and package edges carry a file and a line. A namespace edge also carries the two symbols
// of the earliest occurrence and AdditionalCount, which is every later occurrence of that same
// namespace pair. Empty symbol strings are stored as null.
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
  /// <param name="fromSymbol">The symbol in <paramref name="file"/> that uses another type, or <see langword="null"/>.</param>
  /// <param name="toSymbol">The used symbol, or <see langword="null"/>.</param>
  /// <param name="additionalCount">How many later occurrences of the same pair this edge stands for.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="file"/> is null or empty.</exception>
  /// <exception cref="ArgumentOutOfRangeException">
  /// Thrown when <paramref name="line"/> is below 1 or <paramref name="additionalCount"/> is negative.
  /// </exception>
  public GraphEvidence
  (
    string file,
    int line,
    string? fromSymbol = null,
    string? toSymbol = null,
    int additionalCount = 0
  )
  {
    ArgumentException.ThrowIfNullOrEmpty(file);
    if (line < 1)
    {
      throw new ArgumentOutOfRangeException(nameof(line), line, "Evidence line is 1-based.");
    }

    if (additionalCount < 0)
    {
      throw new ArgumentOutOfRangeException(nameof(additionalCount), additionalCount, "Additional count cannot be negative.");
    }

    File = file.Replace('\\', '/');
    Line = line;
    FromSymbol = string.IsNullOrEmpty(fromSymbol) ? null : fromSymbol;
    ToSymbol = string.IsNullOrEmpty(toSymbol) ? null : toSymbol;
    AdditionalCount = additionalCount;
  }

  /// <summary>The declaring file, relative to the solution directory, with <c>/</c> separators.</summary>
  public string File { get; }

  /// <summary>The 1-based line of the declaring element.</summary>
  public int Line { get; }

  /// <summary>The symbol that uses the other type, or <see langword="null"/> when the edge is not a namespace use.</summary>
  public string? FromSymbol { get; }

  /// <summary>The used symbol, or <see langword="null"/> when the edge is not a namespace use.</summary>
  public string? ToSymbol { get; }

  /// <summary>How many later occurrences of the same pair this edge stands for. Zero when only one was seen.</summary>
  public int AdditionalCount { get; }
}
