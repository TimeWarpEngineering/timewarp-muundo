#region Purpose
// Violations, unclaimed names, and read failures from one solution check.
#endregion
#region Design
// A violation line is the shape a test asserts: from package, to package, rule, file, and line.
// Unclaimed names join that message only when the caller asked for errors. A missing project or
// a project the namespace reader could not compile is always an error, because the edges of a
// project that did not load are absent and must not look allowed.
#endregion

namespace TimeWarp.Muundo.Conformance;

/// <summary>
/// What <see cref="SolutionConformance.Check"/> found.
/// </summary>
public sealed class ConformanceCheckResult
{
  /// <summary>
  /// Creates a result and builds <see cref="FailureMessage"/> from the errors.
  /// </summary>
  /// <param name="violations">Refused edges, in the order the solution's edges were read.</param>
  /// <param name="unclaimedNames">Observed names no package claims, in first-seen order.</param>
  /// <param name="missingProjects">Projects the solution names that are not on disk.</param>
  /// <param name="projectFailures">Projects that failed to load or compiled with errors.</param>
  /// <exception cref="ArgumentNullException">Thrown when a parameter is null.</exception>
  public ConformanceCheckResult
  (
    IReadOnlyList<ConformanceViolation> violations,
    IReadOnlyList<UnclaimedNameFinding> unclaimedNames,
    IReadOnlyList<MissingProject> missingProjects,
    IReadOnlyList<ProjectReadFailure> projectFailures
  )
  {
    ArgumentNullException.ThrowIfNull(violations);
    ArgumentNullException.ThrowIfNull(unclaimedNames);
    ArgumentNullException.ThrowIfNull(missingProjects);
    ArgumentNullException.ThrowIfNull(projectFailures);
    Violations = violations;
    UnclaimedNames = unclaimedNames;
    MissingProjects = missingProjects;
    ProjectFailures = projectFailures;
    FailureMessage = BuildFailureMessage(violations, unclaimedNames, missingProjects, projectFailures);
  }

  /// <summary>Refused edges, in the order the solution's edges were read.</summary>
  public IReadOnlyList<ConformanceViolation> Violations { get; }

  /// <summary>Observed names no package claims, in first-seen order. Each says whether it is an error.</summary>
  public IReadOnlyList<UnclaimedNameFinding> UnclaimedNames { get; }

  /// <summary>Projects the solution names that are not on disk.</summary>
  public IReadOnlyList<MissingProject> MissingProjects { get; }

  /// <summary>Projects that failed to load or compiled with errors.</summary>
  public IReadOnlyList<ProjectReadFailure> ProjectFailures { get; }

  /// <summary>
  /// The errors, one per line. A violation is <c>{from} -&gt; {to} refused by {rule} at {file}:{line}</c>.
  /// Empty when <see cref="HasErrors"/> is <see langword="false"/>.
  /// </summary>
  public string FailureMessage { get; }

  /// <summary>
  /// Whether the check failed. Unclaimed names count only when they are errors.
  /// A missing project or a project that failed to compile counts.
  /// </summary>
  public bool HasErrors => FailureMessage.Length > 0;

  /// <summary>
  /// Throws when <see cref="HasErrors"/> is <see langword="true"/>.
  /// </summary>
  /// <exception cref="InvalidOperationException">Thrown with <see cref="FailureMessage"/> when the check failed.</exception>
  public void ThrowIfFailed()
  {
    if (HasErrors)
    {
      throw new InvalidOperationException(FailureMessage);
    }
  }

  private static string BuildFailureMessage
  (
    IReadOnlyList<ConformanceViolation> violations,
    IReadOnlyList<UnclaimedNameFinding> unclaimedNames,
    IReadOnlyList<MissingProject> missingProjects,
    IReadOnlyList<ProjectReadFailure> projectFailures
  )
  {
    List<string> lines = [];
    foreach (ConformanceViolation violation in violations)
    {
      lines.Add(violation.Message);
    }

    foreach (UnclaimedNameFinding finding in unclaimedNames)
    {
      if (finding.IsError)
      {
        lines.Add(finding.Message);
      }
    }

    foreach (MissingProject missing in missingProjects)
    {
      lines.Add($"Missing project '{missing.Path}' at {missing.SolutionFile}:{missing.Line}");
    }

    foreach (ProjectReadFailure failure in projectFailures)
    {
      if (failure.Diagnostics.Count == 0)
      {
        lines.Add($"Project '{failure.Project}' at {failure.Path} failed.");
        continue;
      }

      foreach (string diagnostic in failure.Diagnostics)
      {
        lines.Add($"Project '{failure.Project}' at {failure.Path} failed: {diagnostic}");
      }
    }

    return string.Join('\n', lines);
  }
}
