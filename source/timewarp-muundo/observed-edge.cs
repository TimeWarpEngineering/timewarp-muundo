#region Purpose
// One observed reference from a project to a project or a package.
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
  /// <param name="from">The name of the project that declares the reference.</param>
  /// <param name="to">The name of the referenced project or package.</param>
  /// <param name="kind">Which kind of reference this is.</param>
  /// <param name="evidence">The file and line that declare the reference.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="from"/> or <paramref name="to"/> is null or empty.</exception>
  public ObservedEdge(string from, string to, ObservedEdgeKind kind, GraphEvidence evidence)
  {
    ArgumentException.ThrowIfNullOrEmpty(from);
    ArgumentException.ThrowIfNullOrEmpty(to);
    From = from;
    To = to;
    Kind = kind;
    Evidence = evidence;
  }

  /// <summary>The project that declares the reference.</summary>
  public string From { get; }

  /// <summary>The referenced project or package.</summary>
  public string To { get; }

  /// <summary>Which kind of reference this is.</summary>
  public ObservedEdgeKind Kind { get; }

  /// <summary>The file and line that declare the reference.</summary>
  public GraphEvidence Evidence { get; }
}
