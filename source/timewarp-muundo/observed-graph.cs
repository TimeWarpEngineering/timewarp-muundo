#region Purpose
// An immutable graph of the projects, packages, and namespaces a solution references.
#endregion
#region Design
// The constructor sorts and rejects duplicate nodes and edges, so two reads of the same files
// return the same order (ordinal by name, then kind, then source package id for edges). NamePairs is every edge, including
// SourcePackage, projected to (from, to) in that same order. A caller that must leave source
// packages out filters Edges by Kind first.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// The projects, packages, and references observed in one solution.
/// </summary>
public sealed class ObservedGraph
{
  /// <summary>
  /// Creates a graph. Nodes are ordered by name, then kind. Edges are ordered by from, then to, then kind, then source package id.
  /// </summary>
  /// <param name="nodes">The observed nodes. A name and kind may appear once.</param>
  /// <param name="edges">The observed edges. Each combination of from, to, kind, and source package id may appear once.</param>
  /// <exception cref="ArgumentNullException">Thrown when <paramref name="nodes"/> or <paramref name="edges"/> is null.</exception>
  /// <exception cref="ArgumentException">Thrown when a node or an edge is duplicated.</exception>
  public ObservedGraph(IEnumerable<ObservedNode> nodes, IEnumerable<ObservedEdge> edges)
  {
    ArgumentNullException.ThrowIfNull(nodes);
    ArgumentNullException.ThrowIfNull(edges);
    Nodes = OrderNodes(nodes);
    Edges = OrderEdges(edges);
    ObservedNamePair[] pairs = new ObservedNamePair[Edges.Count];
    for (int index = 0; index < Edges.Count; index++)
    {
      ObservedEdge edge = Edges[index];
      pairs[index] = new ObservedNamePair(edge.From, edge.To);
    }

    NamePairs = pairs;
  }

  /// <summary>Nodes in ordinal name order, then by kind.</summary>
  public IReadOnlyList<ObservedNode> Nodes { get; }

  /// <summary>Edges in ordinal order of from, then to, then kind, then source package id.</summary>
  public IReadOnlyList<ObservedEdge> Edges { get; }

  /// <summary>
  /// The (from, to) names of <see cref="Edges"/>, in the same order.
  /// Every edge kind is included, including <see cref="ObservedEdgeKind.SourcePackage"/>.
  /// A caller that must leave source packages out filters <see cref="Edges"/> by
  /// <see cref="ObservedEdgeKind"/> first.
  /// </summary>
  public IReadOnlyList<ObservedNamePair> NamePairs { get; }

  private static ObservedNode[] OrderNodes(IEnumerable<ObservedNode> nodes)
  {
    ObservedNode[] ordered = nodes
      .OrderBy(node => node.Name, StringComparer.Ordinal)
      .ThenBy(node => node.Kind)
      .ToArray();

    for (int index = 0; index < ordered.Length; index++)
    {
      ArgumentNullException.ThrowIfNull(ordered[index]);
      if (index == 0) continue;
      ObservedNode previous = ordered[index - 1];
      ObservedNode node = ordered[index];
      if (string.Equals(previous.Name, node.Name, StringComparison.Ordinal) && previous.Kind == node.Kind)
      {
        throw new ArgumentException($"Duplicate {node.Kind} node '{node.Name}'.", nameof(nodes));
      }
    }

    return ordered;
  }

  private static ObservedEdge[] OrderEdges(IEnumerable<ObservedEdge> edges)
  {
    ObservedEdge[] ordered = edges
      .OrderBy(edge => edge.From, StringComparer.Ordinal)
      .ThenBy(edge => edge.To, StringComparer.Ordinal)
      .ThenBy(edge => edge.Kind)
      .ThenBy(edge => edge.SourcePackageId, StringComparer.Ordinal)
      .ToArray();

    for (int index = 0; index < ordered.Length; index++)
    {
      ArgumentNullException.ThrowIfNull(ordered[index]);
      if (index == 0) continue;
      ObservedEdge previous = ordered[index - 1];
      ObservedEdge edge = ordered[index];
      if (string.Equals(previous.From, edge.From, StringComparison.Ordinal)
        && string.Equals(previous.To, edge.To, StringComparison.Ordinal)
        && previous.Kind == edge.Kind
        && string.Equals(previous.SourcePackageId, edge.SourcePackageId, StringComparison.Ordinal))
      {
        throw new ArgumentException($"Duplicate {edge.Kind} edge '{edge.From}' -> '{edge.To}'.", nameof(edges));
      }
    }

    return ordered;
  }
}
