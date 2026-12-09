#region Purpose
// Options for how SolutionConformance treats names no package claims and projects a solution leaves out.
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

  /// <summary>
  /// When <see langword="true"/>, a project file under the solution's directory that the solution does not
  /// list is an error. When <see langword="false"/>, it is a warning and does not fail the check.
  /// Only a solution input has unlisted projects.
  /// </summary>
  public bool UnlistedProjectsAreErrors { get; init; }
}
