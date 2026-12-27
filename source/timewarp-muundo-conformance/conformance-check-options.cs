#region Purpose
// Options for how SolutionConformance treats names no package claims and projects a solution leaves out.
#endregion

namespace TimeWarp.Muundo.Conformance;

/// <summary>
/// Options for <see cref="SolutionConformance.Check"/>.
/// </summary>
public sealed record ConformanceCheckOptions
{
  /// <summary>Unclaimed names of these kinds fail the check. Other kinds produce warnings.</summary>
  public IReadOnlyList<ObservedNodeKind> UnclaimedErrorKinds { get; init; } = [ObservedNodeKind.Project];

  /// <summary>
  /// Files or folders relative to the solution directory whose unlisted projects may remain warnings.
  /// Each entry must match at least one unlisted project. All other unlisted projects fail the check.
  /// </summary>
  public IReadOnlyList<string> AcceptedUnlistedPaths { get; init; } = [];
}
