#region Purpose
// Options for which namespace uses NamespaceReader keeps.
#endregion
#region Design
// A framework type can share a namespace with a source type. Filter each use before grouping edges.
#endregion

namespace TimeWarp.Muundo.Roslyn;

/// <summary>
/// Which uses <see cref="NamespaceReader.Read"/> keeps.
/// </summary>
public sealed record NamespaceReadOptions
{
  /// <summary>
  /// When <see langword="true"/>, only uses of types with a source location are kept,
  /// including generated and source-package types.
  /// </summary>
  public bool SolutionNamespacesOnly { get; init; } = true;
}
