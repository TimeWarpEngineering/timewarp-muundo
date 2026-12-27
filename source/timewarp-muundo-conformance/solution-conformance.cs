#region Purpose
// Runs a Ramani package model over the dependencies Muundo observed in a solution.
#endregion
#region Design
// The core packages stay free of Ramani. This type is the join: by default it reads projects and namespaces,
// maps each end to a bound name, and calls PackageConformance.Check one edge at a time so the
// refusal keeps that edge's file and line. A project end uses the assembly name. A namespace end
// uses the namespace. A package id is already the bound name. A project edge of kind SourcePackage,
// and a namespace edge whose SourcePackageId is set, stay source-package edges: Ramani allows those
// by a merge, not by a Depends. Every other kind is a reference. Includes left off the graph are
// returned on the result. Unresolved project includes and assembly names fail the check. A package
// include is reported and does not fail the check, because the text still contains $( and names no
// package. An unclaimed name is recorded once, at the first edge that mentions it, then any node
// that never appeared on an edge is added in ordinal order. Edges without readable targets fail
// before model binding. A project file the solution does not list is a warning unless the options
// make it an error.
//
// The readers and assembly-name map share one ProjectSet. By default Check waits for NamespaceReader
// to load the workspace. ProjectOnly skips NamespaceReader and returns an empty namespace result.
// The caller must opt in because a bound name may be an assembly or a namespace, so the model
// cannot tell us whether namespace rules apply. ProjectOnly still checks unknown package kinds
// because no compile failure would expose an unrestored project.
// For unknown package kinds, a Depends can allow the fallback reference even when a source package
// would require a merge. Ask Ramani about both kinds before accepting such an edge.
#endregion

namespace TimeWarp.Muundo.Conformance;

/// <summary>
/// Checks a solution against a <see cref="PackageModelDefinition"/>.
/// </summary>
public static class SolutionConformance
{
  /// <summary>
  /// Reads <paramref name="solutionPath"/> and judges its edges against <paramref name="definition"/>.
  /// </summary>
  /// <param name="definition">The built package model.</param>
  /// <param name="solutionPath">
  /// A <c>.slnx</c> or <c>.sln</c> file, a <c>.csproj</c> file (read with every project it references), or a
  /// directory (its solution, or every <c>*.csproj</c> under it when it has none).
  /// </param>
  /// <param name="options">
  /// Which dependencies to check and how to treat unclaimed names and unlisted projects.
  /// <see langword="null"/> checks projects and namespaces and reports both findings as warnings.
  /// </param>
  /// <returns>
  /// Reader results, findings and errors. The namespace result is empty for a project-only check.
  /// </returns>
  /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is null.</exception>
  /// <exception cref="ArgumentException">
  /// Thrown when <paramref name="solutionPath"/> is empty, is not a solution, a project, or a directory, or is a
  /// directory with no solution and no project.
  /// </exception>
  /// <exception cref="System.Xml.XmlException">Thrown when the solution contains malformed XML. The message names its path.</exception>
  /// <exception cref="InvalidOperationException">Thrown when two projects have the same file name and different paths.</exception>
  public static ConformanceCheckResult Check
  (
    PackageModelDefinition definition,
    string solutionPath,
    ConformanceCheckOptions? options = null
  )
  {
    ArgumentNullException.ThrowIfNull(definition);
    ArgumentException.ThrowIfNullOrWhiteSpace(solutionPath);
    ConformanceCheckOptions checkOptions = options ?? new ConformanceCheckOptions();

    ProjectSet projectSet = SolutionReader.ListProjects(solutionPath);
    SolutionReadResult projects = SolutionReader.Read(projectSet);
    HashSet<string> unreadable = projects.ProjectFailures.Select(projectReadFailure => projectReadFailure.Project).ToHashSet(StringComparer.Ordinal);
    Dictionary<string, string> assemblies = projectSet.Projects
      .Where(projectSetEntry => projectSetEntry.AssemblyName is not null && !unreadable.Contains(projectSetEntry.Name))
      .ToDictionary(projectSetEntry => projectSetEntry.Name, projectSetEntry => projectSetEntry.AssemblyName!, StringComparer.Ordinal);
    NamespaceReadResult namespaces = checkOptions.ProjectOnly
      ? new NamespaceReadResult(new ObservedGraph([], []), [])
      : NamespaceReader.Read(projectSet);

    List<MappedEdge> edges = [];
    AddProjectEdges(projects, assemblies, edges);
    AddNamespaceEdges(namespaces.Graph, edges);

    Dictionary<(string Project, string PackageId), UnknownPackageKind> unknownKinds =
      projects.UnknownPackageKinds.ToDictionary(unknownPackageKind => (unknownPackageKind.Project, unknownPackageKind.PackageId));
    List<UnknownPackageKind> unknownKindErrors = [];
    List<ConformanceViolation> violations = [];
    List<UnclaimedNameFinding> unclaimed = [];
    Dictionary<string, GraphEvidence> evidence = new(StringComparer.Ordinal);
    HashSet<string> seenUnclaimed = new(StringComparer.Ordinal);

    foreach (MappedEdge edge in edges)
    {
      Remember(evidence, edge.ObservedDependency.From, edge.ObservedEdge.Evidence);
      Remember(evidence, edge.ObservedDependency.To, edge.ObservedEdge.Evidence);

      PackageConformanceResult one = PackageConformance.Check(definition, [edge.ObservedDependency]);
      if (one.Violations.Count > 0)
      {
        PackageViolation violation = one.Violations[0];
        violations.Add
        (
          new ConformanceViolation(violation.FromPackage, violation.ToPackage, violation.RuleId, edge.ObservedEdge)
        );
      }
      else if (edge.ObservedEdge.Kind == ObservedEdgeKind.PackageReference &&
               one.UnclaimedNames.Count == 0 &&
               unknownKinds.TryGetValue((edge.ObservedEdge.From, edge.ObservedEdge.To), out UnknownPackageKind? unknownPackageKind))
      {
        ObservedDependency sourceObservedDependency = new(edge.ObservedDependency.From, edge.ObservedDependency.To, ObservedDependencyKind.SourcePackage);
        if (PackageConformance.Check(definition, [sourceObservedDependency]).Violations.Count > 0)
        {
          unknownKindErrors.Add(unknownPackageKind);
        }
      }

      foreach (string name in one.UnclaimedNames)
      {
        AddUnclaimed(unclaimed, seenUnclaimed, evidence, name, checkOptions.UnclaimedNamesAreErrors);
      }
    }

    List<string> leftovers = [];
    foreach (string name in NodeNames(projects.Graph, namespaces.Graph, assemblies))
    {
      if (seenUnclaimed.Contains(name)) continue;
      if (definition.FindPackageByBoundName(name) is not null) continue;
      leftovers.Add(name);
    }

    leftovers.Sort(StringComparer.Ordinal);
    foreach (string name in leftovers)
    {
      AddUnclaimed(unclaimed, seenUnclaimed, evidence, name, checkOptions.UnclaimedNamesAreErrors);
    }

    string solutionFile = Path.GetFileName(projectSet.InputPath);
    UnlistedProjectFinding[] unlisted = projects.UnlistedProjects
      .Select(path => new UnlistedProjectFinding(path, solutionFile, checkOptions.UnlistedProjectsAreErrors))
      .ToArray();

    return new ConformanceCheckResult(projects, namespaces, violations, unclaimed, unlisted, unknownKindErrors);
  }

  private static void AddProjectEdges
  (
    SolutionReadResult projects,
    IReadOnlyDictionary<string, string> assemblies,
    List<MappedEdge> edges
  )
  {
    HashSet<ObservedEdge> unresolved = [.. projects.UnresolvedProjectEdges];
    foreach (ObservedEdge edge in projects.Graph.Edges)
    {
      if (unresolved.Contains(edge)) continue;
      if (!assemblies.TryGetValue(edge.From, out string? from)) continue;
      string? to = edge.To;
      if (edge.Kind == ObservedEdgeKind.ProjectReference && !assemblies.TryGetValue(edge.To, out to)) continue;
      ObservedDependencyKind kind = edge.Kind == ObservedEdgeKind.SourcePackage
        ? ObservedDependencyKind.SourcePackage
        : ObservedDependencyKind.Reference;
      edges.Add(new MappedEdge(new ObservedDependency(from, to, kind), edge));
    }
  }

  private static void AddNamespaceEdges(ObservedGraph graph, List<MappedEdge> edges)
  {
    foreach (ObservedEdge edge in graph.Edges)
    {
      ObservedDependencyKind kind = edge.SourcePackageId is null
        ? ObservedDependencyKind.Reference
        : ObservedDependencyKind.SourcePackage;
      edges.Add(new MappedEdge(new ObservedDependency(edge.From, edge.To, kind), edge));
    }
  }

  private static HashSet<string> NodeNames
  (
    ObservedGraph projects,
    ObservedGraph namespaces,
    IReadOnlyDictionary<string, string> assemblies
  )
  {
    HashSet<string> names = new(StringComparer.Ordinal);
    foreach (ObservedNode node in projects.Nodes)
    {
      if (node.Kind != ObservedNodeKind.Project) names.Add(node.Name);
      else if (assemblies.TryGetValue(node.Name, out string? assembly)) names.Add(assembly);
    }

    foreach (ObservedNode node in namespaces.Nodes)
    {
      if (node.Kind == ObservedNodeKind.Namespace)
      {
        names.Add(node.Name);
      }
    }

    return names;
  }

  private static void Remember(Dictionary<string, GraphEvidence> evidence, string name, GraphEvidence site)
  {
    if (!evidence.ContainsKey(name))
    {
      evidence.Add(name, site);
    }
  }

  private static void AddUnclaimed
  (
    List<UnclaimedNameFinding> unclaimed,
    HashSet<string> seen,
    Dictionary<string, GraphEvidence> evidence,
    string name,
    bool isError
  )
  {
    if (!seen.Add(name)) return;
    GraphEvidence? site = evidence.TryGetValue(name, out GraphEvidence found) ? found : null;
    unclaimed.Add(new UnclaimedNameFinding(name, isError, site));
  }

  private readonly record struct MappedEdge(ObservedDependency ObservedDependency, ObservedEdge ObservedEdge);
}
