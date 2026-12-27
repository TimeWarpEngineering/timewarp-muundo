#region Purpose
// Reads namespace-to-namespace uses from a solution, a project, or a directory of projects.
#endregion
#region Design
// The input resolves through SolutionReader.ListProjects, and failure paths are relative to that root.
// MSBuild can load additional projects. Walk them to retain namespace uses and report their paths.
// MSBuild is registered in a separate type before this type's load method is compiled, so the
// locator runs before Microsoft.Build loads. Each project is opened on its own: a load failure is
// recorded and the remaining projects are still read. Compile errors are recorded and the symbols
// that did bind are still walked. Read blocks on the workspace because the call shape is synchronous.
// The block is off the caller thread via Task.Run so a caller with a synchronization context does
// not deadlock. The workspace's build host is reached through reflection-based JSON, so the calling
// process has to allow that and dynamic code. A file-based app turns both off unless its properties
// say otherwise. A project document under that project's obj directory is generated: the SDK writes
// AssemblyInfo and AssemblyAttributes there and lists them as documents.
#endregion

namespace TimeWarp.Muundo.Roslyn;

/// <summary>
/// Reads namespace-to-namespace uses from compiled symbols.
/// </summary>
public static class NamespaceReader
{
  /// <summary>
  /// Reads <paramref name="path"/>: a <c>.slnx</c> or <c>.sln</c> file, a <c>.csproj</c> file, or a directory.
  /// The input names the same projects <see cref="SolutionReader.Read(string)"/> reads.
  /// </summary>
  /// <param name="path">The solution, the project, or a directory.</param>
  /// <param name="options">Which uses to keep. <see langword="null"/> keeps solution namespaces and includes generated and source-package types.</param>
  /// <returns>The namespace graph and any project that failed to load or compiled with errors.</returns>
  /// <exception cref="ArgumentException">
  /// Thrown when <paramref name="path"/> is empty, is not a solution, a project, or a directory, or is a directory with no solution and no project.
  /// </exception>
  /// <exception cref="InvalidOperationException">Thrown when two projects have the same file name and different paths.</exception>
  public static NamespaceReadResult Read(string path, NamespaceReadOptions? options = null)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    return Read(SolutionReader.ListProjects(path), options);
  }

  /// <summary>
  /// Reads the projects in <paramref name="projects"/>, as returned by <see cref="SolutionReader.ListProjects"/>.
  /// </summary>
  /// <param name="projects">The project set to read.</param>
  /// <param name="options">Which uses to keep. <see langword="null"/> keeps solution namespaces and includes generated and source-package types.</param>
  /// <returns>The namespace graph and any project that failed to load or compiled with errors.</returns>
  /// <exception cref="ArgumentNullException">Thrown when <paramref name="projects"/> is null.</exception>
  public static NamespaceReadResult Read(ProjectSet projects, NamespaceReadOptions? options = null)
  {
    ArgumentNullException.ThrowIfNull(projects);
    NamespaceReadOptions readOptions = options ?? new NamespaceReadOptions();
    MsBuildRegistration.Ensure();
    return Task.Run(() => ReadAsync(projects, readOptions)).GetAwaiter().GetResult();
  }

  private static async Task<NamespaceReadResult> ReadAsync(ProjectSet projectSet, NamespaceReadOptions options)
  {
    string solutionDirectory = projectSet.RootDirectory;
    string[] projects = projectSet.Projects.Select(project => project.FullPath).ToArray();

    using MSBuildWorkspace workspace = MSBuildWorkspace.Create();
    ProjectFailureLog failures = new();
    foreach (string projectPath in projects)
    {
      if (IsOpen(workspace.CurrentSolution, projectPath)) continue;
      try
      {
        await workspace.OpenProjectAsync(projectPath).ConfigureAwait(false);
      }
      catch (Exception exception) when (IsLoadFailure(exception))
      {
        Exception reported = exception is AggregateException aggregate && aggregate.InnerException is not null
          ? aggregate.InnerException
          : exception;
        failures.Add
        (
          Path.GetFileNameWithoutExtension(projectPath),
          Relative(solutionDirectory, projectPath),
          reported.GetType().Name + ": " + reported.Message
        );
      }
    }

    AddWorkspaceFailures(workspace, solutionDirectory, failures);

    HashSet<string> listed = new(projects, OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
    SortedSet<string> outside = new(StringComparer.Ordinal);
    NamespaceGraphBuilder builder = new();
    foreach (Project project in workspace.CurrentSolution.Projects)
    {
      if (!string.Equals(project.Language, LanguageNames.CSharp, StringComparison.Ordinal)) continue;
      if (!string.IsNullOrEmpty(project.FilePath) && !listed.Contains(Path.GetFullPath(project.FilePath)))
      {
        outside.Add(Relative(solutionDirectory, project.FilePath));
      }

      await WalkProjectAsync(project, solutionDirectory, options, builder, failures).ConfigureAwait(false);
    }

    return new NamespaceReadResult(builder.ToGraph(options.SolutionNamespacesOnly), failures.ToArray())
    {
      ProjectsOutsideSet = outside.ToArray()
    };
  }

  private static async Task WalkProjectAsync
  (
    Project project,
    string solutionDirectory,
    NamespaceReadOptions options,
    NamespaceGraphBuilder builder,
    ProjectFailureLog failures
  )
  {
    if (string.IsNullOrEmpty(project.FilePath)) return;
    string name = Path.GetFileNameWithoutExtension(project.FilePath);
    string relativeProject = Relative(solutionDirectory, project.FilePath);
    Compilation? compilation = await project.GetCompilationAsync().ConfigureAwait(false);
    if (compilation is null)
    {
      failures.Add(name, relativeProject, "The project produced no compilation.");
      return;
    }

    foreach (Diagnostic diagnostic in compilation.GetDiagnostics())
    {
      if (diagnostic.Severity != DiagnosticSeverity.Error || diagnostic.IsSuppressed) continue;
      failures.Add(name, relativeProject, diagnostic.Id + ": " + diagnostic.GetMessage());
    }

    string? projectDirectory = Path.GetDirectoryName(project.FilePath);
    IReadOnlyList<string> folders = SourcePackageFiles.FoldersFor(projectDirectory);
    foreach (SyntaxTree tree in compilation.SyntaxTrees)
    {
      if (options.ExcludeGeneratedCode && IsGenerated(project, tree)) continue;
      bool packageFile = SourcePackageFiles.TryGetId(tree.FilePath, folders, out string packageId);
      if (options.ExcludeSourcePackageTypes && packageFile) continue;

      SemanticModel? model = compilation.GetSemanticModel(tree);
      NamespaceUseWalker walker = new
      (
        model,
        name,
        solutionDirectory,
        folders,
        packageFile ? packageId : null,
        options.ExcludeSourcePackageTypes,
        builder
      );
      walker.Visit(tree.GetRoot());
    }
  }

  private static bool IsGenerated(Project project, SyntaxTree tree)
  {
    if (string.IsNullOrEmpty(tree.FilePath)
      || SourcePackageFiles.IsGeneratorOutput(tree.FilePath)
      || IsUnderProjectIntermediate(project, tree.FilePath))
    {
      return true;
    }

    foreach (Document document in project.Documents)
    {
      if (string.Equals(document.FilePath, tree.FilePath, StringComparison.OrdinalIgnoreCase))
      {
        return false;
      }
    }

    return true;
  }

  private static bool IsUnderProjectIntermediate(Project project, string filePath)
  {
    if (string.IsNullOrEmpty(project.FilePath)) return false;
    string? projectDirectory = Path.GetDirectoryName(project.FilePath);
    if (string.IsNullOrEmpty(projectDirectory)) return false;
    string intermediate = Path.GetFullPath(Path.Combine(projectDirectory, "obj"));
    string full = Path.GetFullPath(filePath);
    char separator = Path.DirectorySeparatorChar;
    string prefix = intermediate.TrimEnd(separator, Path.AltDirectorySeparatorChar) + separator;
    return full.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
  }

  private static void AddWorkspaceFailures
  (
    MSBuildWorkspace workspace,
    string solutionDirectory,
    ProjectFailureLog failures
  )
  {
    HashSet<string> loaded = new(StringComparer.OrdinalIgnoreCase);
    foreach (Project project in workspace.CurrentSolution.Projects)
    {
      if (!string.IsNullOrEmpty(project.FilePath)) loaded.Add(Path.GetFullPath(project.FilePath));
    }

    foreach (WorkspaceDiagnostic diagnostic in workspace.Diagnostics)
    {
      if (diagnostic.Kind != WorkspaceDiagnosticKind.Failure) continue;
      string? extracted = ExtractProjectPath(diagnostic.Message);
      if (extracted is not null && File.Exists(extracted) && loaded.Contains(Path.GetFullPath(extracted)))
      {
        continue;
      }

      string name = extracted is null ? "unknown" : Path.GetFileNameWithoutExtension(extracted);
      string relative = extracted is null ? "unknown" : Relative(solutionDirectory, extracted);
      failures.Add(name, relative, diagnostic.Message);
    }
  }

  private static string? ExtractProjectPath(string message)
  {
    int end = message.IndexOf(".csproj", StringComparison.OrdinalIgnoreCase);
    if (end < 0) return null;
    end += ".csproj".Length;
    int start = Math.Max(message.LastIndexOf('\'', end - 1), message.LastIndexOf('"', end - 1));
    if (start < 0) start = message.LastIndexOf(' ', end - 1);
    start = start < 0 ? 0 : start + 1;
    string path = message[start..end].Trim();
    return path.Length == 0 ? null : path;
  }

  private static bool IsOpen(Solution solution, string projectPath)
  {
    foreach (Project project in solution.Projects)
    {
      if (string.Equals(project.FilePath, projectPath, StringComparison.OrdinalIgnoreCase)) return true;
    }

    return false;
  }

  private static bool IsLoadFailure(Exception exception)
  {
    if (exception is OperationCanceledException) return false;
    if (exception is IOException
      or InvalidOperationException
      or ArgumentException
      or System.Xml.XmlException
      or AggregateException)
    {
      return true;
    }

    // InvalidProjectFileException lives in the MSBuild assemblies the locator loads from the SDK.
    string? name = exception.GetType().FullName;
    return name is not null && name.EndsWith("InvalidProjectFileException", StringComparison.Ordinal);
  }

  private static string Relative(string solutionDirectory, string fullPath)
  {
    return Path.GetRelativePath(solutionDirectory, fullPath).Replace('\\', '/');
  }
}
