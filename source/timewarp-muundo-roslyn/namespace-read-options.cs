#region Purpose
// Options for which namespace uses NamespaceReader keeps.
#endregion
#region Design
// Solution namespaces are the default so a layering check is not flooded with System and package
// namespaces. Source-package types and source-generated trees stay in unless the caller opts out.
#endregion

namespace TimeWarp.Muundo.Roslyn;

/// <summary>
/// Which uses <see cref="NamespaceReader.Read"/> keeps.
/// </summary>
public sealed record NamespaceReadOptions
{
  /// <summary>
  /// When <see langword="true"/>, edges whose target namespace is not declared in the solution are dropped.
  /// </summary>
  public bool SolutionNamespacesOnly { get; init; } = true;

  /// <summary>
  /// When <see langword="true"/>, types whose source file sits under a NuGet packages folder are left out.
  /// </summary>
  public bool ExcludeSourcePackageTypes { get; init; }

  /// <summary>
  /// When <see langword="true"/>, source-generated trees are left out, and so are project documents
  /// under the project's intermediate output directory (<c>obj/</c>), such as the SDK's assembly attributes.
  /// A checked-in file outside that directory stays.
  /// </summary>
  public bool ExcludeGeneratedCode { get; init; }
}
