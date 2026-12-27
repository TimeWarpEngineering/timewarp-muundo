#region Purpose
// Reads a .slnx, .sln, .csproj, or a directory of projects into an observed graph.
#endregion
#region Design
// Keep the core reader free of runtime NuGet dependencies. Roslyn belongs in TimeWarp.Muundo.Roslyn
// so reading project files alone needs only the .NET libraries. Build-time analyzers are separate.
// The type keeps the name SolutionReader so existing .slnx calls do not change; a solution is still
// the usual input. ListProjects (ProjectSetReader) turns the input into a ProjectSet, and Read
// walks that set. Projects in the set become Project nodes with the set's parent. A file that is
// not on disk is reported on the result and skipped, so one missing project does not fail the read.
// An unreadable project is reported on ProjectFailures and contributes no outgoing references.
// Resolve edges only after the full set of readable targets is known.
// Package kind comes from PackageAssetIndex. The same reference declared twice keeps the evidence
// that sorts first by file path, then line, so the graph does not depend on import order. A node
// name that contains $( is left off the graph and reported on UnresolvedReferences. A package name
// is the Include text. A project name is the file name, so $(SourceDirectory)x/x.csproj stays a
// project named x. Named edges stay on the graph. UnresolvedProjectEdges lists targets missing
// from the readable set. Literal paths must match the listed path. With a property in the directory,
// only the unique project name is known. Evidence files are relative to the set's root.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// Reads project and package references from a <c>.slnx</c> or <c>.sln</c> solution, a <c>.csproj</c>
/// and the projects it references, or a directory of projects.
/// </summary>
public static class SolutionReader
{
  /// <summary>
  /// Reads <paramref name="path"/>: a <c>.slnx</c> or <c>.sln</c> file, a <c>.csproj</c> file, or a directory.
  /// A directory that holds a <c>.slnx</c> (or else a <c>.sln</c>) reads that solution; any other directory reads
  /// every <c>*.csproj</c> under it. A project file reads that project and every project it reaches through
  /// <c>ProjectReference</c>. A project path listed twice is read once. Two projects with the same file name and
  /// different paths fail the read.
  /// </summary>
  /// <param name="path">The solution file, the project file, or a directory.</param>
  /// <returns>
  /// The graph, any missing or unreadable projects, any package whose kind is unknown, any assembly name or include whose node name contains
  /// <c>$(</c>, and, for a solution, the project files on disk it does not list.
  /// </returns>
  /// <exception cref="ArgumentException">
  /// Thrown when <paramref name="path"/> is empty, is not a solution, a project, or a directory, or is a directory with no solution and no project.
  /// </exception>
  /// <exception cref="XmlException">Thrown when the solution contains malformed XML. The message names its path.</exception>
  /// <exception cref="InvalidOperationException">Thrown when two projects have the same file name and different paths.</exception>
  public static SolutionReadResult Read(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    return Read(ListProjects(path));
  }

  /// <summary>
  /// Reads the projects in <paramref name="projects"/>, as returned by <see cref="ListProjects"/>.
  /// </summary>
  /// <param name="projects">The project set to read.</param>
  /// <returns>The same result <see cref="Read(string)"/> returns for the input the set came from.</returns>
  /// <exception cref="ArgumentNullException">Thrown when <paramref name="projects"/> is null.</exception>
  public static SolutionReadResult Read(ProjectSet projects)
  {
    ArgumentNullException.ThrowIfNull(projects);
    string root = projects.RootDirectory;

    GraphAccumulator accumulator = new();
    List<UnknownPackageKind> unknown = [];
    List<UnresolvedReference> unresolved = [];

    List<ProjectReadFailure> failures = [];
    Dictionary<string, string> targets = new(StringComparer.Ordinal);
    List<(ProjectSetEntry Project, IReadOnlyList<ProjectFileReader.DeclaredReference> References)> readable = [];
    List<ObservedEdge> unresolvedEdges = [];
    foreach (ProjectSetEntry projectSetEntry in projects.Projects)
    {
      accumulator.AddProject(projectSetEntry.Name, projectSetEntry.Parent);
      if (!File.Exists(projectSetEntry.FullPath)) continue;
      ProjectFileReader projectFileReader = projectSetEntry.ProjectFileReader;
      if (projectFileReader.Diagnostic is { } failure)
      {
        string message = failure.File is null ? failure.Message : $"{ProjectSetReader.RelativeTo(root, failure.File)}: {failure.Message}";
        failures.Add(new ProjectReadFailure(projectSetEntry.Name, ProjectSetReader.RelativeTo(root, projectSetEntry.FullPath), [message]));
        continue;
      }

      if (projectSetEntry.AssemblyName is null && projectFileReader.LastAssemblyDeclaration is { } assemblyDeclaration)
      {
        unresolved.Add
        (
          new UnresolvedReference
          (
            assemblyDeclaration.Value,
            ProjectSetReader.RelativeTo(root, assemblyDeclaration.File),
            assemblyDeclaration.Line,
            UnresolvedReferenceKind.AssemblyName
          )
        );
      }

      targets.Add(projectSetEntry.Name, projectSetEntry.FullPath);
      readable.Add((projectSetEntry, projectFileReader.References));
    }

    foreach ((ProjectSetEntry projectSetEntry, IReadOnlyList<ProjectFileReader.DeclaredReference> references) in readable)
    {
      ReadProject(projectSetEntry, references, root, accumulator, unknown, unresolved, targets, unresolvedEdges);
    }

    return new SolutionReadResult(accumulator.ToGraph(), projects, unknown, unresolved)
    {
      ProjectFailures = failures
        .OrderBy(projectReadFailure => projectReadFailure.Project, StringComparer.Ordinal)
        .ThenBy(projectReadFailure => projectReadFailure.Path, StringComparer.Ordinal)
        .ToArray(),
      UnresolvedProjectEdges = unresolvedEdges
        .OrderBy(edge => edge.From, StringComparer.Ordinal)
        .ThenBy(edge => edge.To, StringComparer.Ordinal)
        .ThenBy(edge => edge.Evidence.File, StringComparer.Ordinal)
        .ThenBy(edge => edge.Evidence.Line)
        .ToArray()
    };
  }

  /// <summary>
  /// Resolves <paramref name="path"/> to the projects <see cref="Read(string)"/> reads, following references for a project input.
  /// </summary>
  /// <param name="path">A <c>.slnx</c> or <c>.sln</c> file, a <c>.csproj</c> file, or a directory.</param>
  /// <returns>The projects, the root their paths are relative to, missing projects, and unlisted projects.</returns>
  /// <exception cref="ArgumentException">
  /// Thrown when <paramref name="path"/> is empty, is not a solution, a project, or a directory, or is a directory with no solution and no project.
  /// </exception>
  /// <exception cref="XmlException">Thrown when the solution contains malformed XML. The message names its path.</exception>
  /// <exception cref="InvalidOperationException">Thrown when two projects have the same file name and different paths.</exception>
  public static ProjectSet ListProjects(string path)
  {
    return ProjectSetReader.Read(path);
  }

  private static void ReadProject
  (
    ProjectSetEntry project,
    IReadOnlyList<ProjectFileReader.DeclaredReference> references,
    string solutionDirectory,
    GraphAccumulator accumulator,
    List<UnknownPackageKind> unknown,
    List<UnresolvedReference> unresolved,
    IReadOnlyDictionary<string, string> targets,
    List<ObservedEdge> unresolvedEdges
  )
  {
    string projectDirectory = Path.GetDirectoryName(project.FullPath) ?? solutionDirectory;
    PackageAssetIndex assets = PackageAssetIndex.Load(projectDirectory);
    Dictionary<(string To, ObservedEdgeKind Kind), GraphEvidence> edges = new();

    foreach (ProjectFileReader.DeclaredReference reference in references)
    {
      GraphEvidence evidence = new(ProjectSetReader.RelativeTo(solutionDirectory, reference.File), reference.Line);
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
        if (!targets.TryGetValue(to, out string? target)
          || (!NameHasProperty(reference.Include)
            && !ProjectSetReader.PathComparer.Equals(Path.GetFullPath(reference.Include.Replace('\\', '/'), projectDirectory), target)))
        {
          unresolvedEdges.Add(new ObservedEdge(project.Name, to, kind, evidence));
        }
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
    PackageAssetIndex.Classification classification = assets.TryClassify(packageId);
    if (classification is UnknownPackageKindReason reason)
    {
      unknown.Add(new UnknownPackageKind(project, packageId, reason));
    }

    return classification is true ? ObservedEdgeKind.SourcePackage : ObservedEdgeKind.PackageReference;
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
        ProjectSetReader.RelativeTo(solutionDirectory, reference.File),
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

  private sealed class GraphAccumulator
  {
    private readonly Dictionary<(string Name, ObservedNodeKind Kind), ObservedNode> Nodes = new();
    private readonly List<ObservedEdge> Edges = [];

    internal void AddProject(string name, string? parent)
    {
      AddNode(new ObservedNode(name, ObservedNodeKind.Project, parent));
    }

    internal void AddReferencedProject(string name)
    {
      AddNode(new ObservedNode(name, ObservedNodeKind.Project, parent: null));
    }

    internal void AddPackage(string name)
    {
      AddNode(new ObservedNode(name, ObservedNodeKind.Package, parent: null));
    }

    internal void AddEdge(string from, string to, ObservedEdgeKind kind, GraphEvidence evidence)
    {
      Edges.Add(new ObservedEdge(from, to, kind, evidence));
    }

    internal ObservedGraph ToGraph()
    {
      return new ObservedGraph(Nodes.Values, Edges);
    }

    private void AddNode(ObservedNode node)
    {
      Nodes.TryAdd((node.Name, node.Kind), node);
    }
  }
}
