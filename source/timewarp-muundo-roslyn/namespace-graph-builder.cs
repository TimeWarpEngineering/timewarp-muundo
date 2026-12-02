#region Purpose
// Folds namespace declarations and uses into one ObservedGraph.
#endregion
#region Design
// One edge per namespace pair. The kept occurrence is the earliest by file path, then line, then
// span, then symbol name. AdditionalCount is the rest. A namespace node lists every project that
// declared it. Parent nodes exist so dotted names nest, and they carry projects only when a project
// declared that exact namespace. SolutionNamespacesOnly drops edges whose target was not declared.
#endregion

namespace TimeWarp.Muundo.Roslyn;

internal sealed class NamespaceGraphBuilder
{
  private readonly record struct Site
  (
    string File,
    int Line,
    int SpanStart,
    string FromSymbol,
    string ToSymbol,
    string? SourcePackageId
  );

  private readonly HashSet<string> Declared = new(StringComparer.Ordinal);
  private readonly Dictionary<string, HashSet<string>> Projects = new(StringComparer.Ordinal);
  private readonly Dictionary<string, string> PackageIds = new(StringComparer.Ordinal);
  private readonly Dictionary<(string From, string To), List<Site>> Uses = new();
  private readonly HashSet<(string File, int SpanStart, string From, string To, string FromSymbol, string ToSymbol)> Seen = new();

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
    if (!Seen.Add((file, spanStart, from, to, fromSymbol, toSymbol))) return;
    (string From, string To) key = (from, to);
    if (!Uses.TryGetValue(key, out List<Site>? sites))
    {
      sites = [];
      Uses.Add(key, sites);
    }

    sites.Add(new Site(file, line, spanStart, fromSymbol, toSymbol, sourcePackageId));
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

    foreach (KeyValuePair<(string From, string To), List<Site>> use in Uses)
    {
      if (solutionNamespacesOnly && !Declared.Contains(use.Key.To)) continue;
      AddNode(use.Key.From, nodes, added);
      AddNode(use.Key.To, nodes, added);
      edges.Add(ToEdge(use.Key.From, use.Key.To, use.Value));
    }

    return new ObservedGraph(nodes, edges);
  }

  private ObservedEdge ToEdge(string from, string to, List<Site> sites)
  {
    sites.Sort(CompareSites);
    Site first = sites[0];
    string? packageId = null;
    foreach (Site site in sites)
    {
      if (site.SourcePackageId is null) continue;
      packageId = site.SourcePackageId;
      break;
    }

    GraphEvidence evidence = new(first.File, first.Line, first.FromSymbol, first.ToSymbol, sites.Count - 1);
    return new ObservedEdge(from, to, ObservedEdgeKind.NamespaceUse, evidence, packageId);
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
