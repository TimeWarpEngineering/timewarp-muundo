#region Purpose
// Options for how SolutionConformance treats names no package claims.
#endregion

namespace TimeWarp.Muundo.Conformance;

/// <summary>
/// Options for <see cref="SolutionConformance.Check"/>.
/// </summary>
public sealed record ConformanceCheckOptions
{
  /// <summary>
  /// When <see langword="true"/>, an observed name no package claims is an error.
  /// When <see langword="false"/>, that name is a warning and does not fail the check.
  /// </summary>
  public bool UnclaimedNamesAreErrors { get; init; }
}
