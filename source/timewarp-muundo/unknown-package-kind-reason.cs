#region Purpose
// Why a package reference could not be classified.
#endregion

namespace TimeWarp.Muundo;

/// <summary>Why the assets file could not establish the package kind.</summary>
public enum UnknownPackageKindReason
{
  /// <summary>The project has no obj/project.assets.json.</summary>
  AssetsFileAbsent,

  /// <summary>The assets file could not be read or parsed.</summary>
  AssetsFileUnreadable,

  /// <summary>The assets file has no entry for this package.</summary>
  PackageAbsent,
}
