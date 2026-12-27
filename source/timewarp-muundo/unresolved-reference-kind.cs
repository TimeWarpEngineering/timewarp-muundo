#region Purpose
// The declaration that contains an unresolved property.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// The declaration that produced an <see cref="UnresolvedReference"/>.
/// </summary>
public enum UnresolvedReferenceKind
{
  /// <summary>A project reference whose file name contains <c>$(</c>.</summary>
  Project,

  /// <summary>A package reference whose include contains <c>$(</c>.</summary>
  Package,

  AssemblyName,
}
