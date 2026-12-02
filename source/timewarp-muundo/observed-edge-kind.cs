#region Purpose
// The kind of one edge in an observed graph.
#endregion
#region Design
// SourcePackage is a source-only package: its files compile into the consumer and it adds no
// assembly reference. PackageReference is every other NuGet edge, including one whose kind could
// not be told apart because obj/project.assets.json was absent.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// The kind of one edge in an <see cref="ObservedGraph"/>.
/// </summary>
public enum ObservedEdgeKind
{
  /// <summary>A project reference from one project to another.</summary>
  ProjectReference,

  /// <summary>A NuGet package reference that is not a source-only package.</summary>
  PackageReference,

  /// <summary>A source-only package. Its files compile into the consumer.</summary>
  SourcePackage,

  /// <summary>A type in one namespace uses a type in another namespace.</summary>
  NamespaceUse,
}
