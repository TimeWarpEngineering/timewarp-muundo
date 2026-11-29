#region Purpose
// Whether an unresolved include is a project reference or a package reference.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// Whether an <see cref="UnresolvedReference"/> came from a project reference or a package reference.
/// </summary>
public enum UnresolvedReferenceKind
{
  /// <summary>A project reference whose file name contains <c>$(</c>.</summary>
  Project,

  /// <summary>A package reference whose include contains <c>$(</c>.</summary>
  Package,
}
