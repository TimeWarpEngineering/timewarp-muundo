#region Purpose
// The kind of one node in an observed graph.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// The kind of one node in an <see cref="ObservedGraph"/>.
/// </summary>
public enum ObservedNodeKind
{
  /// <summary>A project, named by its project file without the extension.</summary>
  Project,

  /// <summary>A NuGet package, named by its package id.</summary>
  Package,

  /// <summary>A namespace, named by its dotted name. The solution reader does not emit this kind.</summary>
  Namespace,
}
