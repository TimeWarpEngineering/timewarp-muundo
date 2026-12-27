#region Purpose
// Fills a Pele PackageDiagram from an observed graph.
#endregion
#region Design
// A namespace is nested by its dotted name, so a parent that the graph did not list is added.
// A project's parent is the solution-folder path, split on '/' into a chain of folder packages.
// Each id is kind:name so even a project and its enclosing folder can share a name.
// NamespaceDepth keeps that many leading segments. An edge whose ends collapse to one package
// is dropped. OmitPackageNodes drops package nodes, and edges that named them go with them.
// A violation pair matches the edge's own names or, for a namespace use, the collapsed names.
// Pele names PackageEdge's kind and status properties PackageEdgeKind and PackageEdgeStatus.
#endregion

namespace TimeWarp.Muundo.Pele;

internal sealed class PackageDiagramWriter
{
  private readonly ObservedGraph Graph;
  private readonly PackageDiagramOptions Options;
  private readonly HashSet<(string From, string To)> Violations;
  private readonly Dictionary<NodeKey, PackageNode> Nodes = new();

  public PackageDiagramWriter
  (
    ObservedGraph graph,
    IEnumerable<ObservedNamePair>? violations,
    PackageDiagramOptions options
  )
  {
    Graph = graph;
    Options = options;
    Violations = Copy(violations);
  }

  public PackageDiagram Write()
  {
    AddNodes();
    PackageDiagram diagram = new();

    foreach (PackageNode packageNode in Nodes.Values.OrderBy(static packageNode => packageNode.Id, StringComparer.Ordinal))
    {
      diagram.Packages.Add(packageNode);
    }

    foreach (EdgeDraft edge in Edges())
    {
      diagram.Edges.Add
      (
        new PackageEdge
        {
          FromId = edge.FromId,
          ToId = edge.ToId,
          PackageEdgeKind = edge.Kind,
          PackageEdgeStatus = edge.Violation ? PackageEdgeStatus.Violation : PackageEdgeStatus.Observed,
        }
      );
    }

    return diagram;
  }

  private void AddNodes()
  {
    foreach (ObservedNode node in Graph.Nodes)
    {
      switch (node.Kind)
      {
        case ObservedNodeKind.Package when Options.OmitPackageNodes:
          break;
        case ObservedNodeKind.Package:
          Add(new NodeKey(NodeSlot.Package, node.Name), node.Name, parent: null);
          break;
        case ObservedNodeKind.Project:
          Add(new NodeKey(NodeSlot.Project, node.Name), node.Name, FolderChain(node.Parent));
          break;
        case ObservedNodeKind.Namespace:
          EnsureNamespace(Collapse(node.Name));
          break;
        default:
          throw new ArgumentOutOfRangeException(nameof(Graph), node.Kind, "Observed node kind has no package.");
      }
    }
  }

  private void EnsureNamespace(string name)
  {
    NodeKey key = new(NodeSlot.Namespace, name);
    if (Nodes.ContainsKey(key)) return;
    string? parentName = ParentNamespace(name);
    if (parentName is not null)
    {
      EnsureNamespace(parentName);
    }

    Add
    (
      key,
      name,
      parentName is null ? null : new NodeKey(NodeSlot.Namespace, parentName)
    );
  }

  private NodeKey? FolderChain(string? parent)
  {
    if (string.IsNullOrEmpty(parent)) return null;
    string[] segments = parent.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    if (segments.Length == 0) return null;
    string path = "";
    NodeKey? previous = null;
    foreach (string segment in segments)
    {
      path = path.Length == 0 ? segment : path + "/" + segment;
      NodeKey key = new(NodeSlot.Folder, path);
      Add(key, segment, previous);
      previous = key;
    }

    return previous;
  }

  private void Add(NodeKey key, string label, NodeKey? parent)
  {
    if (Nodes.ContainsKey(key)) return;
    Nodes.Add
    (
      key,
      new PackageNode
      {
        Id = key.Id,
        Label = label,
        ParentId = parent?.Id,
        Stereotype = key.Stereotype,
      }
    );
  }

  private List<EdgeDraft> Edges()
  {
    Dictionary<(string From, string To, PackageEdgeKind Kind), bool> merged = new();
    foreach (ObservedEdge edge in Graph.Edges)
    {
      if (!TryId(edge, fromEnd: true, out string fromId)) continue;
      if (!TryId(edge, fromEnd: false, out string toId)) continue;
      if (string.Equals(fromId, toId, StringComparison.Ordinal)) continue;
      (string From, string To, PackageEdgeKind Kind) key = (fromId, toId, MapKind(edge.Kind));
      bool violation = IsViolation(edge);
      if (merged.TryGetValue(key, out bool existing))
      {
        merged[key] = existing || violation;
      }
      else
      {
        merged.Add(key, violation);
      }
    }

    List<EdgeDraft> edges = new(merged.Count);
    foreach (KeyValuePair<(string From, string To, PackageEdgeKind Kind), bool> pair in merged)
    {
      edges.Add(new EdgeDraft(pair.Key.From, pair.Key.To, pair.Key.Kind, pair.Value));
    }

    edges.Sort(static (left, right) =>
    {
      int from = string.Compare(left.FromId, right.FromId, StringComparison.Ordinal);
      if (from != 0) return from;
      int to = string.Compare(left.ToId, right.ToId, StringComparison.Ordinal);
      return to != 0 ? to : left.Kind.CompareTo(right.Kind);
    });
    return edges;
  }

  private bool TryId(ObservedEdge edge, bool fromEnd, out string id)
  {
    string name = fromEnd ? edge.From : edge.To;
    NodeSlot slot = SlotFor(edge.Kind, fromEnd);
    if (slot == NodeSlot.Namespace)
    {
      name = Collapse(name);
    }

    if (Nodes.TryGetValue(new NodeKey(slot, name), out PackageNode? packageNode))
    {
      id = packageNode.Id;
      return true;
    }

    id = "";
    return false;
  }

  private bool IsViolation(ObservedEdge edge)
  {
    if (Violations.Contains((edge.From, edge.To))) return true;
    if (edge.Kind != ObservedEdgeKind.NamespaceUse) return false;
    return Violations.Contains((Collapse(edge.From), Collapse(edge.To)));
  }

  private string Collapse(string name)
  {
    if (Options.NamespaceDepth is not int depth) return name;
    string[] parts = name.Split('.');
    if (parts.Length <= depth) return name;
    return string.Join('.', parts.Take(depth));
  }

  private static PackageEdgeKind MapKind(ObservedEdgeKind kind) => kind switch
  {
    ObservedEdgeKind.ProjectReference => PackageEdgeKind.Dependency,
    ObservedEdgeKind.PackageReference => PackageEdgeKind.Import,
    ObservedEdgeKind.NamespaceUse => PackageEdgeKind.Access,
    ObservedEdgeKind.SourcePackage => PackageEdgeKind.Merge,
    _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Observed edge kind has no package edge."),
  };

  private static NodeSlot SlotFor(ObservedEdgeKind kind, bool fromEnd) => kind switch
  {
    ObservedEdgeKind.ProjectReference => NodeSlot.Project,
    ObservedEdgeKind.PackageReference => fromEnd ? NodeSlot.Project : NodeSlot.Package,
    ObservedEdgeKind.SourcePackage => fromEnd ? NodeSlot.Project : NodeSlot.Package,
    ObservedEdgeKind.NamespaceUse => NodeSlot.Namespace,
    _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Observed edge kind has no package slot."),
  };

  private static string? ParentNamespace(string name)
  {
    int dot = name.LastIndexOf('.');
    return dot <= 0 ? null : name[..dot];
  }

  private static HashSet<(string From, string To)> Copy(IEnumerable<ObservedNamePair>? violations)
  {
    HashSet<(string From, string To)> set = [];
    if (violations is null) return set;
    foreach (ObservedNamePair pair in violations)
    {
      ArgumentException.ThrowIfNullOrEmpty(pair.From);
      ArgumentException.ThrowIfNullOrEmpty(pair.To);
      set.Add((pair.From, pair.To));
    }

    return set;
  }

  private enum NodeSlot
  {
    Project,
    Package,
    Namespace,
    Folder,
  }

  private readonly record struct NodeKey(NodeSlot Slot, string Name)
  {
    public string Id => $"{Stereotype}:{Name}";

    public string Stereotype => Slot switch
    {
      NodeSlot.Project => "project",
      NodeSlot.Package => "package",
      NodeSlot.Namespace => "namespace",
      NodeSlot.Folder => "folder",
      _ => throw new ArgumentOutOfRangeException(nameof(Slot), Slot, "Node slot has no stereotype."),
    };
  }

  private readonly record struct EdgeDraft(string FromId, string ToId, PackageEdgeKind Kind, bool Violation);
}
