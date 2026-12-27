#region Purpose
// Controls the scope and severity of solution conformance checks.
#endregion

namespace TimeWarp.Muundo.Conformance;

/// <summary>
/// Options for <see cref="SolutionConformance.Check"/>.
/// </summary>
public sealed record ConformanceCheckOptions
{
  /// <summary>
  /// When <see langword="true"/>, check only project and package references without compiling the solution.
  /// A project-level check does not see namespace dependencies or compile failures.
  /// The default checks namespaces too, since a bound name may be an assembly or a namespace.
  /// </summary>
  public bool ProjectOnly { get; init; }

  /// <summary>Unclaimed names of these kinds fail the check. Other kinds produce warnings.</summary>
  public IReadOnlyList<ObservedNodeKind> UnclaimedErrorKinds { get; init; } = [ObservedNodeKind.Project];

  /// <summary>
  /// Files or folders relative to the solution directory whose unlisted projects may remain warnings.
  /// Each entry must match at least one unlisted project. All other unlisted projects fail the check.
  /// </summary>
  public IReadOnlyList<string> AcceptedUnlistedPaths { get; init; } = [];
}
