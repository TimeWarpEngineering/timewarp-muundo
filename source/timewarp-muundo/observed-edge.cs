#region Purpose
// One observed reference from a project or a namespace to another name.
#endregion
#region Design
// SourcePackageId marks an edge whose type comes from a source-only package. Project and package
// edges leave it null. The namespace reader sets it; the solution reader does not.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// One edge in an <see cref="ObservedGraph"/>.
/// </summary>
public sealed record ObservedEdge
{
  /// <summary>
  /// Creates an edge.
  /// </summary>
  /// <param name="from">The project or namespace that declares the reference.</param>
  /// <param name="to">The referenced project, package, or namespace.</param>
  /// <param name="kind">Which kind of reference this is.</param>
  /// <param name="evidence">The file, line, and, for a namespace use, the two symbols.</param>
  /// <param name="sourcePackageId">The source-only package that contributed the used type, or <see langword="null"/>.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="from"/> or <paramref name="to"/> is null or empty.</exception>
  public ObservedEdge
  (
    string from,
    string to,
    ObservedEdgeKind kind,
    GraphEvidence evidence,
    string? sourcePackageId = null
  )
  {
    ArgumentException.ThrowIfNullOrEmpty(from);
    ArgumentException.ThrowIfNullOrEmpty(to);
    From = from;
    To = to;
    Kind = kind;
    Evidence = evidence;
    SourcePackageId = string.IsNullOrEmpty(sourcePackageId) ? null : sourcePackageId;
  }

  /// <summary>The project or namespace that declares the reference.</summary>
  public string From { get; }

  /// <summary>The referenced project, package, or namespace.</summary>
  public string To { get; }

  /// <summary>Which kind of reference this is.</summary>
  public ObservedEdgeKind Kind { get; }

  /// <summary>The file and line that declare the reference, and the symbols when this is a namespace use.</summary>
  public GraphEvidence Evidence { get; }

  /// <summary>The source-only package that contributed the used type, or <see langword="null"/>.</summary>
  public string? SourcePackageId { get; }
}
