#region Purpose
// What a caller can choose when an observed graph is drawn.
#endregion
#region Design
// OmitPackageNodes drops NuGet package nodes. NamespaceDepth folds a namespace deeper than that
// many dotted segments into the ancestor at that depth. Null leaves every namespace as its own
// package. Direction is Pele's: TB, TD, BT, LR, or RL. Anything else is drawn top to bottom.
#endregion

namespace TimeWarp.Muundo.Pele;

/// <summary>
/// Options for drawing an <see cref="ObservedGraph"/> with <see cref="ObservedPackageDiagram"/>.
/// </summary>
public sealed class PackageDiagramOptions
{
  /// <summary>
  /// Gets a value indicating whether NuGet package nodes are left out.
  /// Edges that end at those nodes are left out with them. Defaults to <see langword="false"/>.
  /// </summary>
  public bool OmitPackageNodes { get; init; }

  /// <summary>
  /// Gets how many leading segments of a namespace are drawn.
  /// A namespace with more segments is drawn as that ancestor.
  /// <see langword="null"/> draws every namespace under its own name.
  /// </summary>
  public int? NamespaceDepth { get; init; }

  /// <summary>Gets the title drawn above the diagram. <see langword="null"/> draws none.</summary>
  public string? Title { get; init; }

  /// <summary>
  /// Gets the direction the diagram runs in: <c>TB</c>, <c>TD</c>, <c>BT</c>, <c>LR</c>, or <c>RL</c>.
  /// Defaults to <c>TB</c>.
  /// </summary>
  public string Direction { get; init; } = "TB";
}
