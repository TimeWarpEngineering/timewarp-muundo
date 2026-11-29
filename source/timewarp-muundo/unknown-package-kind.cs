#region Purpose
// A package reference whose source-only-or-ordinary kind could not be read.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// A package reference the reader could not classify as ordinary or source-only.
/// The edge stays <see cref="ObservedEdgeKind.PackageReference"/>.
/// </summary>
public sealed record UnknownPackageKind
{
  /// <summary>The assets file next to the project is not on disk.</summary>
  public const string AssetsFileAbsent = "obj/project.assets.json is absent, so the package kind is unknown.";

  /// <summary>The assets file has no entry for this package.</summary>
  public const string PackageAbsent = "The package is absent from obj/project.assets.json, so the package kind is unknown.";

  /// <summary>The assets file is not JSON the reader could parse.</summary>
  public const string AssetsFileUnreadable = "obj/project.assets.json could not be read, so the package kind is unknown.";

  /// <summary>
  /// Creates an unknown-kind report.
  /// </summary>
  /// <param name="project">The project that declares the package reference.</param>
  /// <param name="packageId">The package id as written.</param>
  /// <param name="reason">Why the kind is unknown. One of the constants on this type.</param>
  /// <exception cref="ArgumentException">Thrown when a parameter is null or empty.</exception>
  public UnknownPackageKind(string project, string packageId, string reason)
  {
    ArgumentException.ThrowIfNullOrEmpty(project);
    ArgumentException.ThrowIfNullOrEmpty(packageId);
    ArgumentException.ThrowIfNullOrEmpty(reason);
    Project = project;
    PackageId = packageId;
    Reason = reason;
  }

  /// <summary>The project that declares the package reference.</summary>
  public string Project { get; }

  /// <summary>The package id as written.</summary>
  public string PackageId { get; }

  /// <summary>Why the kind is unknown.</summary>
  public string Reason { get; }
}
