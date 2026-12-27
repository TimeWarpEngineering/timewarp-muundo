#region Purpose
// Folds namespace declarations and uses into one ObservedGraph.
#endregion
#region Design
// One edge per namespace pair and source package id. Keep the earliest use by file path, line,
// span, then symbol name. AdditionalCount is the rest. A namespace node lists every project that
// declared it. Parent nodes exist so dotted names nest, and they carry projects only when a project
// declared that exact namespace. SolutionNamespacesOnly drops edges whose target was not declared.
#endregion

namespace TimeWarp.Muundo.Roslyn;

internal sealed class NamespaceGraphBuilder
{
  private readonly record struct EdgeKey(string From, string To, string? SourcePackageId);

  private readonly record struct Site
  (
    string File,
    int Line,
    int SpanStart,
    string FromSymbol,
    string ToSymbol
  );

  private readonly HashSet<string> Declared = new(StringComparer.Ordinal);
  private readonly Dictionary<string, HashSet<string>> Projects = new(StringComparer.Ordinal);
  private readonly Dictionary<string, string> PackageIds = new(StringComparer.Ordinal);
  private readonly Dictionary<EdgeKey, List<Site>> Uses = new();
  private readonly HashSet<(string File, int SpanStart, EdgeKey Key, string FromSymbol, string ToSymbol)> Seen = new();

  internal void Declare(string namespaceName, string project, string? packageId)
  {
    if (namespaceName.Length == 0 || project.Length == 0) return;
    Declared.Add(namespaceName);
    if (!Projects.TryGetValue(namespaceName, out HashSet<string>? projects))
    {
      projects = new HashSet<string>(StringComparer.Ordinal);
      Projects.Add(namespaceName, projects);
    }

    projects.Add(project);
    if (packageId is null) return;
    if (!PackageIds.TryGetValue(namespaceName, out string? existing)
      || string.Compare(packageId, existing, StringComparison.Ordinal) < 0)
    {
      PackageIds[namespaceName] = packageId;
    }
  }

  internal void AddUse
  (
    string from,
    string to,
    string file,
    int line,
    int spanStart,
    string fromSymbol,
    string toSymbol,
    string? sourcePackageId
  )
  {
    if (from.Length == 0 || to.Length == 0 || string.Equals(from, to, StringComparison.Ordinal)) return;
    EdgeKey edgeKey = new(from, to, sourcePackageId);
    if (!Seen.Add((file, spanStart, edgeKey, fromSymbol, toSymbol))) return;
    if (!Uses.TryGetValue(edgeKey, out List<Site>? sites))
    {
      sites = [];
      Uses.Add(edgeKey, sites);
    }

    sites.Add(new Site(file, line, spanStart, fromSymbol, toSymbol));
  }

  internal ObservedGraph ToGraph(bool solutionNamespacesOnly)
  {
    List<ObservedNode> nodes = [];
    List<ObservedEdge> edges = [];
    HashSet<string> added = new(StringComparer.Ordinal);

    foreach (string declared in Declared)
    {
      AddNode(declared, nodes, added);
    }

    foreach ((EdgeKey edgeKey, List<Site> sites) in Uses)
    {
      if (solutionNamespacesOnly && !Declared.Contains(edgeKey.To)) continue;
      AddNode(edgeKey.From, nodes, added);
      AddNode(edgeKey.To, nodes, added);
      edges.Add(ToEdge(edgeKey, sites));
    }

    return new ObservedGraph(nodes, edges);
  }

  private static ObservedEdge ToEdge(EdgeKey edgeKey, List<Site> sites)
  {
    sites.Sort(CompareSites);
    Site first = sites[0];
    GraphEvidence evidence = new(first.File, first.Line, first.FromSymbol, first.ToSymbol, sites.Count - 1);
    return new ObservedEdge(edgeKey.From, edgeKey.To, ObservedEdgeKind.NamespaceUse, evidence, edgeKey.SourcePackageId);
  }

  private void AddNode(string name, List<ObservedNode> nodes, HashSet<string> added)
  {
    if (name.Length == 0 || !added.Add(name)) return;
    string? parent = ParentOf(name);
    if (parent is not null) AddNode(parent, nodes, added);

    string[] projects = Projects.TryGetValue(name, out HashSet<string>? set)
      ? set.OrderBy(project => project, StringComparer.Ordinal).ToArray()
      : [];
    PackageIds.TryGetValue(name, out string? packageId);
    nodes.Add(new ObservedNode(name, ObservedNodeKind.Namespace, parent, projects, packageId));
  }

  private static string? ParentOf(string name)
  {
    int dot = name.LastIndexOf('.');
    return dot <= 0 ? null : name[..dot];
  }

  private static int CompareSites(Site left, Site right)
  {
    int file = string.Compare(left.File, right.File, StringComparison.Ordinal);
    if (file != 0) return file;
    int line = left.Line.CompareTo(right.Line);
    if (line != 0) return line;
    int span = left.SpanStart.CompareTo(right.SpanStart);
    if (span != 0) return span;
    int fromSymbol = string.Compare(left.FromSymbol, right.FromSymbol, StringComparison.Ordinal);
    return fromSymbol != 0
      ? fromSymbol
      : string.Compare(left.ToSymbol, right.ToSymbol, StringComparison.Ordinal);
  }
}
