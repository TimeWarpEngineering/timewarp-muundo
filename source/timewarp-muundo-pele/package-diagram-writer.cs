#region Purpose
// Fills a Pele PackageDiagram from an observed graph.
#endregion
#region Design
// A namespace is nested by its dotted name, so a parent that the graph did not list is added.
// A project's parent is the solution-folder path, split on '/' into a chain of folder packages.
// Ids are the node names. Two nodes that share a name, or a name that is another node's prefixed
// id, take a slot prefix (project, package, namespace, folder) so Pele's ids stay unique and a
// project is never parented to itself.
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
  private readonly Dictionary<NodeKey, Draft> Drafts = new();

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
    AssignIds();
    PackageDiagram diagram = new();
    diagram.Direction = Options.Direction switch
    {
      "TD" => Direction.TD,
      "BT" => Direction.BT,
      "LR" => Direction.LR,
      "RL" => Direction.RL,
      _ => Direction.TB,
    };

    if (!string.IsNullOrEmpty(Options.Title))
    {
      diagram.Title = Options.Title;
    }

    foreach (Draft draft in Drafts.Values.OrderBy(static draft => draft.Id, StringComparer.Ordinal))
    {
      diagram.Packages.Add
      (
        new PackageNode
        {
          Id = draft.Id,
          Label = draft.Label,
          ParentId = ParentId(draft),
          Stereotype = draft.Stereotype,
          CssClasses = draft.CssClass,
        }
      );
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
          Add(new NodeKey(NodeSlot.Package, node.Name), node.Name, parent: null, "package", "muundo-package");
          break;
        case ObservedNodeKind.Project:
          Add(new NodeKey(NodeSlot.Project, node.Name), node.Name, FolderChain(node.Parent), "project", "muundo-project");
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
    if (Drafts.ContainsKey(key)) return;
    string? parentName = ParentNamespace(name);
    if (parentName is not null)
    {
      EnsureNamespace(parentName);
    }

    Add
    (
      key,
      name,
      parentName is null ? null : new NodeKey(NodeSlot.Namespace, parentName),
      "namespace",
      "muundo-namespace"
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
      Add(key, segment, previous, "folder", "muundo-folder");
      previous = key;
    }

    return previous;
  }

  private void Add(NodeKey key, string label, NodeKey? parent, string stereotype, string cssClass)
  {
    if (Drafts.ContainsKey(key)) return;
    Drafts.Add
    (
      key,
      new Draft
      {
        Key = key,
        Label = label,
        Parent = parent,
        Stereotype = stereotype,
        CssClass = cssClass,
      }
    );
  }

  private void AssignIds()
  {
    Dictionary<string, List<Draft>> byName = new(StringComparer.Ordinal);
    foreach (Draft draft in Drafts.Values)
    {
      AddTo(byName, draft.Key.Name, draft);
    }

    foreach (List<Draft> group in byName.Values)
    {
      bool shared = group.Count > 1;
      foreach (Draft draft in group)
      {
        draft.Id = shared ? Prefixed(draft) : draft.Key.Name;
      }
    }

    int guard = Drafts.Count + 1;
    while (guard-- > 0)
    {
      Dictionary<string, List<Draft>> byId = new(StringComparer.Ordinal);
      foreach (Draft draft in Drafts.Values)
      {
        AddTo(byId, draft.Id, draft);
      }

      bool collided = false;
      foreach (List<Draft> group in byId.Values)
      {
        if (group.Count == 1) continue;
        collided = true;
        bool progressed = false;
        foreach (Draft draft in group)
        {
          string prefixed = Prefixed(draft);
          if (string.Equals(draft.Id, prefixed, StringComparison.Ordinal)) continue;
          draft.Id = prefixed;
          progressed = true;
        }

        if (!progressed)
        {
          throw new InvalidOperationException($"Package id '{group[0].Id}' is shared by more than one node.");
        }
      }

      if (!collided) return;
    }

    throw new InvalidOperationException("Package ids did not become unique.");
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

    if (Drafts.TryGetValue(new NodeKey(slot, name), out Draft? draft))
    {
      id = draft.Id;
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

  private string? ParentId(Draft draft)
  {
    if (draft.Parent is not NodeKey parent) return null;
    return Drafts[parent].Id;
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

  private static string Prefixed(Draft draft) => SlotPrefix(draft.Key.Slot) + ":" + draft.Key.Name;

  private static string SlotPrefix(NodeSlot slot) => slot switch
  {
    NodeSlot.Project => "project",
    NodeSlot.Package => "package",
    NodeSlot.Namespace => "namespace",
    NodeSlot.Folder => "folder",
    _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, "Node slot has no id prefix."),
  };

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

  private static void AddTo(Dictionary<string, List<Draft>> groups, string key, Draft draft)
  {
    if (!groups.TryGetValue(key, out List<Draft>? group))
    {
      group = [];
      groups.Add(key, group);
    }

    group.Add(draft);
  }

  private enum NodeSlot
  {
    Project,
    Package,
    Namespace,
    Folder,
  }

  private readonly record struct NodeKey(NodeSlot Slot, string Name);

  private sealed class Draft
  {
    public required NodeKey Key { get; init; }

    public required string Label { get; init; }

    public NodeKey? Parent { get; init; }

    public required string Stereotype { get; init; }

    public required string CssClass { get; init; }

    public string Id { get; set; } = "";
  }

  private readonly record struct EdgeDraft(string FromId, string ToId, PackageEdgeKind Kind, bool Violation);
}
