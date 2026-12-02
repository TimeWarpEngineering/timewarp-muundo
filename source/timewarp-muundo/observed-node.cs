#region Purpose
// One project, package, or namespace in an observed graph.
#endregion
#region Design
// Projects is empty for a project or package node. A namespace node lists the project file names
// that declare it, in ordinal order, with duplicates removed. Parent is a solution folder for a
// project and the parent namespace for a namespace. SourcePackageId is set when a type in the
// namespace comes from a source-only package. Equality compares those project names in order so
// two nodes built from the same facts match even though the lists are different arrays.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// One node in an <see cref="ObservedGraph"/>.
/// </summary>
public sealed record ObservedNode
{
  /// <summary>
  /// Creates a node.
  /// </summary>
  /// <param name="name">The project file name without its extension, the package id, or a namespace.</param>
  /// <param name="kind">What <paramref name="name"/> names.</param>
  /// <param name="parent">
  /// The solution folder that contains a project, the parent namespace of a namespace, or <see langword="null"/>.
  /// </param>
  /// <param name="projects">Project file names that declare a namespace. Ignored names that are empty are dropped.</param>
  /// <param name="sourcePackageId">The source-only package that contributed a type in this namespace, or <see langword="null"/>.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is null or empty.</exception>
  public ObservedNode
  (
    string name,
    ObservedNodeKind kind,
    string? parent,
    IEnumerable<string>? projects = null,
    string? sourcePackageId = null
  )
  {
    ArgumentException.ThrowIfNullOrEmpty(name);
    Name = name;
    Kind = kind;
    Parent = string.IsNullOrEmpty(parent) ? null : parent;
    Projects = OrderProjects(projects);
    SourcePackageId = string.IsNullOrEmpty(sourcePackageId) ? null : sourcePackageId;
  }

  /// <summary>The project name, package id, or namespace.</summary>
  public string Name { get; }

  /// <summary>What <see cref="Name"/> names.</summary>
  public ObservedNodeKind Kind { get; }

  /// <summary>
  /// The solution folder that contains a project, or the parent namespace of a namespace.
  /// <see langword="null"/> when the node has neither.
  /// </summary>
  public string? Parent { get; }

  /// <summary>
  /// Project file names that declare this namespace, in ordinal order.
  /// Empty for a project node, a package node, and a namespace prefix that no project declares.
  /// </summary>
  public IReadOnlyList<string> Projects { get; }

  /// <summary>The source-only package that contributed a type in this namespace, or <see langword="null"/>.</summary>
  public string? SourcePackageId { get; }

  /// <summary>Compares name, kind, parent, source package, and declaring projects.</summary>
  public bool Equals(ObservedNode? other)
  {
    if (other is null) return false;
    return string.Equals(Name, other.Name, StringComparison.Ordinal)
      && Kind == other.Kind
      && string.Equals(Parent, other.Parent, StringComparison.Ordinal)
      && string.Equals(SourcePackageId, other.SourcePackageId, StringComparison.Ordinal)
      && Projects.SequenceEqual(other.Projects, StringComparer.Ordinal);
  }

  /// <summary>Hash code matching <see cref="Equals(ObservedNode?)"/>.</summary>
  public override int GetHashCode()
  {
    HashCode hash = new();
    hash.Add(Name, StringComparer.Ordinal);
    hash.Add(Kind);
    hash.Add(Parent, StringComparer.Ordinal);
    hash.Add(SourcePackageId, StringComparer.Ordinal);
    foreach (string project in Projects)
    {
      hash.Add(project, StringComparer.Ordinal);
    }

    return hash.ToHashCode();
  }

  private static string[] OrderProjects(IEnumerable<string>? projects)
  {
    if (projects is null) return [];
    return projects
      .Where(project => !string.IsNullOrEmpty(project))
      .Distinct(StringComparer.Ordinal)
      .OrderBy(project => project, StringComparer.Ordinal)
      .ToArray();
  }
}
