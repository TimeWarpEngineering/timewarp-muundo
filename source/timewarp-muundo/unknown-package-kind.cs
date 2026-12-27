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
  /// <summary>
  /// Creates an unknown-kind report.
  /// </summary>
  /// <param name="project">The project that declares the package reference.</param>
  /// <param name="packageId">The package id as written.</param>
  /// <param name="reason">Why the kind is unknown.</param>
  /// <exception cref="ArgumentException">Thrown when the project or package id is null or empty.</exception>
  /// <exception cref="ArgumentOutOfRangeException">Thrown when the reason is undefined.</exception>
  public UnknownPackageKind(string project, string packageId, UnknownPackageKindReason reason)
  {
    ArgumentException.ThrowIfNullOrEmpty(project);
    ArgumentException.ThrowIfNullOrEmpty(packageId);
    if (!Enum.IsDefined(reason)) throw new ArgumentOutOfRangeException(nameof(reason));
    Project = project;
    PackageId = packageId;
    Reason = reason;
  }

  /// <summary>The project that declares the package reference.</summary>
  public string Project { get; }

  /// <summary>The package id as written.</summary>
  public string PackageId { get; }

  /// <summary>Why the kind is unknown.</summary>
  public UnknownPackageKindReason Reason { get; }
}
