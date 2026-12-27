#region Purpose
// One project in a project set: its name, where it is, and the folder the diagram nests it in.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// A project <see cref="SolutionReader.ListProjects"/> found.
/// </summary>
public sealed record ProjectSetEntry
{
  /// <summary>
  /// Creates an entry.
  /// </summary>
  /// <param name="name">The project file name without its extension.</param>
  /// <param name="path">The project path relative to the set's root directory.</param>
  /// <param name="fullPath">The full project path.</param>
  /// <param name="parent">The solution folder, or the project's directory relative to the root when there are no solution folders.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="name"/>, <paramref name="path"/>, or <paramref name="fullPath"/> is null or empty.</exception>
  internal ProjectSetEntry(string name, string path, string fullPath, string? parent)
  {
    ArgumentException.ThrowIfNullOrEmpty(name);
    ArgumentException.ThrowIfNullOrEmpty(path);
    ArgumentException.ThrowIfNullOrEmpty(fullPath);
    Name = name;
    Path = path.Replace('\\', '/');
    FullPath = fullPath;
    Parent = string.IsNullOrEmpty(parent) ? null : parent;
  }

  /// <summary>The project file name without its extension. This is the node name on the graph.</summary>
  public string Name { get; }

  /// <summary>The project path relative to <see cref="ProjectSet.RootDirectory"/>, with <c>/</c> separators.</summary>
  public string Path { get; }

  /// <summary>The full project path.</summary>
  public string FullPath { get; }

  /// <summary>The folder the project nests in, or <see langword="null"/> at the root.</summary>
  public string? Parent { get; }
}
