#region Purpose
// An include whose node name contains $(, reported instead of added to the graph.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// A project or package include whose node name contains <c>$(</c>.
/// The reader does not evaluate the property, so the include is left off the graph.
/// </summary>
public sealed record UnresolvedReference
{
  /// <summary>
  /// Creates an unresolved-reference report.
  /// </summary>
  /// <param name="include">The include text, after the two directory substitutions the reader performs.</param>
  /// <param name="file">The declaring file, relative to the solution directory, with <c>/</c> separators.</param>
  /// <param name="line">The 1-based line of the include element in <paramref name="file"/>.</param>
  /// <param name="kind">Whether this include is a project reference or a package reference.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="include"/> or <paramref name="file"/> is null or empty.</exception>
  /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="line"/> is below 1.</exception>
  public UnresolvedReference(string include, string file, int line, UnresolvedReferenceKind kind)
  {
    ArgumentException.ThrowIfNullOrEmpty(include);
    ArgumentException.ThrowIfNullOrEmpty(file);
    if (line < 1)
    {
      throw new ArgumentOutOfRangeException(nameof(line), line, "Include line is 1-based.");
    }

    Include = include;
    File = file.Replace('\\', '/');
    Line = line;
    Kind = kind;
  }

  /// <summary>The include text the reader could not turn into a node name.</summary>
  public string Include { get; }

  /// <summary>The declaring file, relative to the solution directory.</summary>
  public string File { get; }

  /// <summary>The 1-based line of the include element.</summary>
  public int Line { get; }

  /// <summary>Whether this include is a project reference or a package reference.</summary>
  public UnresolvedReferenceKind Kind { get; }
}
