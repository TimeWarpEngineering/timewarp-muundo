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

  /// <summary>Reserved for the namespace reader. The solution reader does not emit this kind.</summary>
  Namespace,
}
