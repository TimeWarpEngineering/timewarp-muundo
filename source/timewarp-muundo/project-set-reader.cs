#region Purpose
// Resolves a solution, a project, or a directory to the project set SolutionReader and NamespaceReader read.
#endregion
#region Design
// A file is read by its extension: .slnx and .sln are solutions, .csproj is a project. A directory
// that holds a .slnx reads it; otherwise one that holds a .sln reads that; otherwise every *.csproj
// under it (ProjectDiscovery has the skip rule). Several solutions of one kind in a directory pick
// the one named after the directory.
// A project read follows ProjectReference items transitively, including ones a Directory.Build.props
// declares. A relative include is relative to the project's directory, as MSBuild evaluates items. An
// include that still contains $( is not followed. SolutionReader reports an unresolved node name
// on UnresolvedReferences and a named edge without a readable target on UnresolvedProjectEdges.
// A followed project that is not on disk is a missing project at the declaring file and line.
// Traversal stops at an unreadable project, which stays in the set so the graph read reports it.
// With no solution folders a project's parent is its directory relative to the root, or none at the
// root. For a project read the root is the deepest directory that holds every reached project, so a
// sibling reference nests beside the project instead of under '..'.
// A path listed twice is kept once. Two different paths with the same file name fail the read and
// the message names both paths.
#endregion

namespace TimeWarp.Muundo;

internal static class ProjectSetReader
{
  internal static readonly StringComparer PathComparer = OperatingSystem.IsWindows()
    ? StringComparer.OrdinalIgnoreCase
    : StringComparer.Ordinal;

  internal static ProjectSet Read(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    string full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path.Trim()));
    if (File.Exists(full))
    {
      if (HasExtension(full, ".slnx") || HasExtension(full, ".sln")) return FromSolution(full);
      if (HasExtension(full, ".csproj")) return FromProject(full);
      throw new ArgumentException($"Expected a .slnx, .sln, or .csproj file, or a directory. '{path}' is none of those.", nameof(path));
    }

    if (!Directory.Exists(full))
    {
      throw new ArgumentException($"'{path}' is not a .slnx, .sln, or .csproj file, or a directory.", nameof(path));
    }

    string? solution = FindSolution(full, ".slnx", path) ?? FindSolution(full, ".sln", path);
    return solution is null ? FromDirectory(full, path) : FromSolution(solution);
  }

  /// <summary>
  /// The one solution file with <paramref name="extension"/> in <paramref name="directory"/>, or
  /// <see langword="null"/> when there is none.
  /// </summary>
  private static string? FindSolution(string directory, string extension, string argument)
  {
    string[] matches = Directory.EnumerateFiles(directory)
      .Where(file => HasExtension(file, extension))
      .OrderBy(file => file, StringComparer.Ordinal)
      .ToArray();

    if (matches.Length == 0) return null;
    if (matches.Length == 1) return Path.GetFullPath(matches[0]);

    string preferredName = Path.GetFileName(directory) + extension;
    string? preferred = matches.FirstOrDefault
    (
      file => string.Equals(Path.GetFileName(file), preferredName, StringComparison.OrdinalIgnoreCase)
    );
    if (preferred is not null) return Path.GetFullPath(preferred);

    throw new ArgumentException
    (
      $"'{argument}' contains more than one {extension} file: {string.Join(", ", matches.Select(Path.GetFileName))}.",
      nameof(argument)
    );
  }

  private static ProjectSet FromSolution(string solutionPath)
  {
    string root = Path.GetDirectoryName(solutionPath)
      ?? throw new ArgumentException($"'{solutionPath}' has no directory.", nameof(solutionPath));
    string solutionFile = RelativeTo(root, solutionPath);
    IReadOnlyList<SlnxDocument.ProjectEntry> listed = HasExtension(solutionPath, ".slnx")
      ? SlnxDocument.Load(solutionPath)
      : SlnDocument.Load(solutionPath);

    List<ProjectSetEntry> projects = [];
    List<MissingProject> missing = [];
    Dictionary<string, ProjectSetEntry> byName = new(StringComparer.Ordinal);
    HashSet<string> seenPaths = new(PathComparer);
    foreach (SlnxDocument.ProjectEntry project in listed)
    {
      if (!seenPaths.Add(project.FullPath)) continue;
      ProjectSetEntry entry = new(project.Name, project.RelativePath, project.FullPath, project.Parent);
      AddUnique(byName, entry, "The solution names");
      projects.Add(entry);
      if (!File.Exists(project.FullPath))
      {
        missing.Add(new MissingProject(project.RelativePath, solutionFile, project.Line));
      }
    }

    return new ProjectSet
    (
      ProjectSetKind.Solution, solutionPath, root, projects, missing,
      () => ProjectDiscovery.FindProjects(root)
        .Where(file => !seenPaths.Contains(file))
        .Select(file => RelativeTo(root, file))
    );
  }

  private static ProjectSet FromDirectory(string directory, string argument)
  {
    IReadOnlyList<string> files = ProjectDiscovery.FindProjects(directory);
    if (files.Count == 0)
    {
      throw new ArgumentException($"'{argument}' contains no .slnx, .sln, or .csproj file.", nameof(argument));
    }

    List<ProjectSetEntry> projects = [];
    Dictionary<string, ProjectSetEntry> byName = new(StringComparer.Ordinal);
    foreach (string file in files)
    {
      ProjectSetEntry entry = EntryUnder(directory, file);
      AddUnique(byName, entry, "Two projects are named");
      projects.Add(entry);
    }

    return new ProjectSet(ProjectSetKind.Directory, directory, directory, projects, [], static () => []);
  }

  private static ProjectSet FromProject(string projectPath)
  {
    List<(string Path, ProjectFileReader Reader)> reached = [];
    HashSet<string> seen = new(PathComparer) { projectPath };
    List<(string Project, string DeclaringFile, int Line)> missing = [];
    Queue<string> pending = new();
    pending.Enqueue(projectPath);

    while (pending.Count > 0)
    {
      string current = pending.Dequeue();
      ProjectFileReader projectFileReader = new(current);
      reached.Add((current, projectFileReader));
      string projectDirectory = Path.GetDirectoryName(current) ?? string.Empty;
      foreach (ProjectFileReader.DeclaredReference reference in projectFileReader.References)
      {
        if (!reference.IsProject) continue;
        string include = reference.Include.Trim().Replace('\\', '/');
        if (include.Length == 0 || include.Contains("$(", StringComparison.Ordinal)) continue;

        string target = Path.GetFullPath(Path.IsPathRooted(include) ? include : Path.Combine(projectDirectory, include));
        if (!File.Exists(target)) missing.Add((target, reference.File, reference.Line));
        if (!seen.Add(target)) continue;
        pending.Enqueue(target);
      }
    }

    string root = CommonDirectory(reached.Select(item => item.Path).ToArray());
    List<ProjectSetEntry> projects = [];
    Dictionary<string, ProjectSetEntry> byName = new(StringComparer.Ordinal);
    foreach ((string file, ProjectFileReader projectFileReader) in reached)
    {
      ProjectSetEntry entry = EntryUnder(root, file, projectFileReader);
      AddUnique(byName, entry, "Two projects are named");
      projects.Add(entry);
    }

    MissingProject[] missingProjects = missing
      .Select(item => new MissingProject(RelativeTo(root, item.Project), RelativeTo(root, item.DeclaringFile), item.Line))
      .ToArray();

    return new ProjectSet(ProjectSetKind.Project, projectPath, root, projects, missingProjects, static () => []);
  }

  private static ProjectSetEntry EntryUnder(string root, string file, ProjectFileReader? projectFileReader = null)
  {
    string relative = RelativeTo(root, file);
    string? directory = Path.GetDirectoryName(relative)?.Replace('\\', '/');
    string? parent = string.IsNullOrEmpty(directory) || directory == "." ? null : directory;
    return new ProjectSetEntry(Path.GetFileNameWithoutExtension(file), relative, file, parent, projectFileReader);
  }

  private static void AddUnique(Dictionary<string, ProjectSetEntry> byName, ProjectSetEntry entry, string lead)
  {
    if (byName.TryGetValue(entry.Name, out ProjectSetEntry? earlier))
    {
      throw new InvalidOperationException($"{lead} '{entry.Name}' twice: '{earlier.Path}' and '{entry.Path}'.");
    }

    byName.Add(entry.Name, entry);
  }

  private static string CommonDirectory(IReadOnlyList<string> files)
  {
    string common = Path.GetDirectoryName(files[0]) ?? files[0];
    foreach (string file in files)
    {
      string directory = Path.GetDirectoryName(file) ?? file;
      while (!IsSameOrUnder(directory, common))
      {
        string? parent = Path.GetDirectoryName(common);
        if (parent is null) return common;
        common = parent;
      }
    }

    return common;
  }

  private static bool IsSameOrUnder(string directory, string ancestor)
  {
    string relative = Path.GetRelativePath(ancestor, directory).Replace('\\', '/');
    return relative != ".."
      && !relative.StartsWith("../", StringComparison.Ordinal)
      && !Path.IsPathRooted(relative);
  }

  private static bool HasExtension(string path, string extension)
  {
    return string.Equals(Path.GetExtension(path), extension, StringComparison.OrdinalIgnoreCase);
  }

  internal static string RelativeTo(string root, string fullPath)
  {
    return Path.GetRelativePath(root, fullPath).Replace('\\', '/');
  }
}
