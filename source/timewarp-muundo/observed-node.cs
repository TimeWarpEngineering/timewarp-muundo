#region Purpose
// One project, package, or namespace in an observed graph.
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
  /// <param name="parent">The solution folder that contains a project, or <see langword="null"/>.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is null or empty.</exception>
  public ObservedNode(string name, ObservedNodeKind kind, string? parent)
  {
    ArgumentException.ThrowIfNullOrEmpty(name);
    Name = name;
    Kind = kind;
    Parent = string.IsNullOrEmpty(parent) ? null : parent;
  }

  /// <summary>The project name, package id, or namespace.</summary>
  public string Name { get; }

  /// <summary>What <see cref="Name"/> names.</summary>
  public ObservedNodeKind Kind { get; }

  /// <summary>The solution folder that contains a project, with slashes trimmed, or <see langword="null"/>.</summary>
  public string? Parent { get; }
}
