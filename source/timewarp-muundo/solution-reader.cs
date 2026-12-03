#region Purpose
// Reads a .slnx, or a directory that contains one, into an observed graph.
#endregion
#region Design
// Projects named by the solution become Project nodes. A file that is not on disk is reported on
// the result and skipped, so one missing project does not fail the read. A path listed twice is
// read once. Two different paths with the same project file name fail the read, and the message
// names both paths. Package kind comes from PackageAssetIndex. The same reference declared twice
// keeps the evidence that sorts first by file path, then line, so the graph does not depend on
// import order. A node name that contains $( is left off the graph and reported on
// UnresolvedReferences. A package name is the Include text. A project name is the file name,
// so $(SourceDirectory)x/x.csproj stays a project named x. PropertyGroups are not read.
// Resolve is public so a caller that needs the same .slnx does not keep a second copy of this rule.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// Reads project and package references from a <c>.slnx</c> solution.
/// </summary>
public static class SolutionReader
{
  /// <summary>
  /// Reads <paramref name="path"/>, a <c>.slnx</c> file or a directory that contains one.
  /// A project path listed twice is read once. Two projects with the same file name and different paths fail the read.
  /// </summary>
  /// <param name="path">The solution file, or a directory whose <c>.slnx</c> to read.</param>
  /// <returns>The graph, any missing projects, any package whose kind is unknown, and any include whose node name contains <c>$(</c>.</returns>
  /// <exception cref="ArgumentException">Thrown when <paramref name="path"/> is empty or is not a solution file or a directory that contains one.</exception>
  /// <exception cref="InvalidOperationException">Thrown when two projects have the same file name and different paths.</exception>
  public static SolutionReadResult Read(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    string solutionPath = Resolve(path);
    string solutionDirectory = Path.GetDirectoryName(solutionPath)
      ?? throw new ArgumentException($"'{path}' has no directory.", nameof(path));
    string solutionFile = RelativeTo(solutionDirectory, solutionPath);

    GraphAccumulator accumulator = new();
    List<MissingProject> missing = [];
    List<UnknownPackageKind> unknown = [];
    List<UnresolvedReference> unresolved = [];

    foreach (SlnxDocument.ProjectEntry project in DistinctProjects(SlnxDocument.Load(solutionPath)))
    {
      accumulator.AddProject(project.Name, project.Parent);
      if (!File.Exists(project.FullPath))
      {
        missing.Add(new MissingProject(project.RelativePath, solutionFile, project.Line));
        continue;
      }

      ReadProject(project, solutionDirectory, accumulator, unknown, unresolved);
    }

    return new SolutionReadResult(accumulator.ToGraph(), missing, unknown, unresolved);
  }

  /// <summary>
  /// Resolves <paramref name="path"/> to the full path of one <c>.slnx</c> file.
  /// A directory with a single <c>.slnx</c> uses that file. A directory with several uses the file named after the directory.
  /// </summary>
  /// <param name="path">A <c>.slnx</c> file, or a directory that contains one.</param>
  /// <returns>The full path of the solution file.</returns>
  /// <exception cref="ArgumentException">
  /// Thrown when <paramref name="path"/> is not a <c>.slnx</c> file, contains no <c>.slnx</c> file, or contains several and none is named after the directory.
  /// </exception>
  public static string Resolve(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    string full = Path.GetFullPath(path);
    if (File.Exists(full))
    {
      if (!full.EndsWith(".slnx", StringComparison.OrdinalIgnoreCase))
      {
        throw new ArgumentException($"Expected a .slnx file. '{path}' is not one.", nameof(path));
      }

      return full;
    }

    if (!Directory.Exists(full))
    {
      throw new ArgumentException($"'{path}' is not a .slnx file or a directory.", nameof(path));
    }

    string[] matches = Directory.EnumerateFiles(full)
      .Where(file => file.EndsWith(".slnx", StringComparison.OrdinalIgnoreCase))
      .OrderBy(file => file, StringComparer.Ordinal)
      .ToArray();

    if (matches.Length == 1) return Path.GetFullPath(matches[0]);

    string preferredName = Path.GetFileName(full) + ".slnx";
    string? preferred = matches.FirstOrDefault
    (
      file => string.Equals(Path.GetFileName(file), preferredName, StringComparison.OrdinalIgnoreCase)
    );
    if (preferred is not null) return Path.GetFullPath(preferred);

    if (matches.Length == 0)
    {
      throw new ArgumentException($"'{path}' contains no .slnx file.", nameof(path));
    }

    throw new ArgumentException
    (
      $"'{path}' contains more than one .slnx file: {string.Join(", ", matches.Select(Path.GetFileName))}.",
      nameof(path)
    );
  }

  private static void ReadProject
  (
    SlnxDocument.ProjectEntry project,
    string solutionDirectory,
    GraphAccumulator accumulator,
    List<UnknownPackageKind> unknown,
    List<UnresolvedReference> unresolved
  )
  {
    string projectDirectory = Path.GetDirectoryName(project.FullPath) ?? solutionDirectory;
    PackageAssetIndex assets = PackageAssetIndex.Load(projectDirectory);
    Dictionary<(string To, ObservedEdgeKind Kind), GraphEvidence> edges = new();

    foreach (ProjectFileReader.DeclaredReference reference in ProjectFileReader.Read(project.FullPath))
    {
      string to;
      ObservedEdgeKind kind;
      if (reference.IsProject)
      {
        to = ProjectName(reference.Include);
        if (string.IsNullOrEmpty(to)) continue;
        if (NameHasProperty(to))
        {
          AddUnresolved(unresolved, solutionDirectory, reference, UnresolvedReferenceKind.Project);
          continue;
        }

        kind = ObservedEdgeKind.ProjectReference;
        accumulator.AddReferencedProject(to);
      }
      else
      {
        to = reference.Include.Trim();
        if (string.IsNullOrEmpty(to)) continue;
        if (NameHasProperty(to))
        {
          AddUnresolved(unresolved, solutionDirectory, reference, UnresolvedReferenceKind.Package);
          continue;
        }

        kind = ClassifyPackage(project.Name, to, assets, unknown);
        accumulator.AddPackage(to);
      }

      GraphEvidence evidence = new(RelativeTo(solutionDirectory, reference.File), reference.Line);
      (string To, ObservedEdgeKind Kind) key = (to, kind);
      if (!edges.TryGetValue(key, out GraphEvidence existing) || CompareEvidence(evidence, existing) < 0)
      {
        edges[key] = evidence;
      }
    }

    foreach (KeyValuePair<(string To, ObservedEdgeKind Kind), GraphEvidence> edge in edges)
    {
      accumulator.AddEdge(project.Name, edge.Key.To, edge.Key.Kind, edge.Value);
    }
  }

  private static ObservedEdgeKind ClassifyPackage
  (
    string project,
    string packageId,
    PackageAssetIndex assets,
    List<UnknownPackageKind> unknown
  )
  {
    if (!assets.TryClassify(packageId, out bool sourceOnly, out string? reason))
    {
      unknown.Add(new UnknownPackageKind(project, packageId, reason ?? UnknownPackageKind.PackageAbsent));
      return ObservedEdgeKind.PackageReference;
    }

    return sourceOnly ? ObservedEdgeKind.SourcePackage : ObservedEdgeKind.PackageReference;
  }

  private static int CompareEvidence(GraphEvidence left, GraphEvidence right)
  {
    int file = string.Compare(left.File, right.File, StringComparison.Ordinal);
    return file != 0 ? file : left.Line.CompareTo(right.Line);
  }

  private static void AddUnresolved
  (
    List<UnresolvedReference> unresolved,
    string solutionDirectory,
    ProjectFileReader.DeclaredReference reference,
    UnresolvedReferenceKind kind
  )
  {
    unresolved.Add
    (
      new UnresolvedReference
      (
        reference.Include.Trim(),
        RelativeTo(solutionDirectory, reference.File),
        reference.Line,
        kind
      )
    );
  }

  private static bool NameHasProperty(string name)
  {
    return name.Contains("$(", StringComparison.Ordinal);
  }

  private static string ProjectName(string include)
  {
    string normalized = include.Replace('\\', '/');
    return Path.GetFileNameWithoutExtension(normalized);
  }

  private static string RelativeTo(string solutionDirectory, string fullPath)
  {
    string relative = Path.GetRelativePath(solutionDirectory, fullPath);
    return relative.Replace('\\', '/');
  }

  private static List<SlnxDocument.ProjectEntry> DistinctProjects(IReadOnlyList<SlnxDocument.ProjectEntry> projects)
  {
    List<SlnxDocument.ProjectEntry> distinct = [];
    Dictionary<string, SlnxDocument.ProjectEntry> byName = new(StringComparer.Ordinal);
    HashSet<string> seenPaths = new(StringComparer.Ordinal);

    foreach (SlnxDocument.ProjectEntry project in projects)
    {
      if (!seenPaths.Add(project.FullPath)) continue;

      if (byName.TryGetValue(project.Name, out SlnxDocument.ProjectEntry earlier))
      {
        throw new InvalidOperationException
        (
          $"The solution names '{project.Name}' twice: '{earlier.RelativePath}' and '{project.RelativePath}'."
        );
      }

      byName.Add(project.Name, project);
      distinct.Add(project);
    }

    return distinct;
  }

  private sealed class GraphAccumulator
  {
    private readonly Dictionary<(string Name, ObservedNodeKind Kind), ObservedNode> Nodes = new();
    private readonly List<ObservedEdge> Edges = [];

    internal void AddProject(string name, string? parent)
    {
      AddNode(new ObservedNode(name, ObservedNodeKind.Project, parent), rejectParentChange: true);
    }

    internal void AddReferencedProject(string name)
    {
      AddNode(new ObservedNode(name, ObservedNodeKind.Project, parent: null), rejectParentChange: false);
    }

    internal void AddPackage(string name)
    {
      AddNode(new ObservedNode(name, ObservedNodeKind.Package, parent: null), rejectParentChange: false);
    }

    internal void AddEdge(string from, string to, ObservedEdgeKind kind, GraphEvidence evidence)
    {
      Edges.Add(new ObservedEdge(from, to, kind, evidence));
    }

    internal ObservedGraph ToGraph()
    {
      return new ObservedGraph(Nodes.Values, Edges);
    }

    private void AddNode(ObservedNode node, bool rejectParentChange)
    {
      (string Name, ObservedNodeKind Kind) key = (node.Name, node.Kind);
      if (!Nodes.TryGetValue(key, out ObservedNode? existing))
      {
        Nodes.Add(key, node);
        return;
      }

      if (!rejectParentChange) return;

      // A ProjectReference can name the project before the solution entry does.
      // The solution entry owns the folder.
      if (existing.Parent is null)
      {
        Nodes[key] = node;
        return;
      }

      if (!string.Equals(existing.Parent, node.Parent, StringComparison.Ordinal))
      {
        throw new InvalidOperationException($"The solution names '{node.Name}' in two folders.");
      }
    }
  }
}
