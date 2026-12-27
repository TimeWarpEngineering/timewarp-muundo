#region Purpose
// Violations, unclaimed names, unlisted projects, and read failures from one solution check.
#endregion
#region Design
// A violation line is the shape a test asserts: from package, to package, rule, file, and line.
// Unclaimed names and unlisted projects join that message only when the caller asked for errors. A missing project,
// a project that failed to load or compile, an unresolved project include, and a project reference
// whose target is missing, unreadable, or outside the project set always fail the check. Otherwise an edge
// the check could not judge might look allowed.
// An unresolved package include stays on the result and out of the failure message: the include
// still contains $( and names no package.
#endregion

namespace TimeWarp.Muundo.Conformance;

/// <summary>
/// What <see cref="SolutionConformance.Check"/> found.
/// </summary>
public sealed class ConformanceCheckResult
{
  /// <summary>
  /// Creates a result with no unlisted projects and builds <see cref="FailureMessage"/> from the errors.
  /// </summary>
  /// <param name="violations">Refused edges, in the order the solution's edges were read.</param>
  /// <param name="unclaimedNames">Observed names no package claims, in first-seen order.</param>
  /// <param name="missingProjects">Projects the input names that are not on disk.</param>
  /// <param name="projectFailures">Projects that failed to load or compiled with errors.</param>
  /// <param name="unresolvedReferences">Assembly names and reference includes with unresolved properties.</param>
  /// <exception cref="ArgumentNullException">Thrown when a parameter is null.</exception>
  public ConformanceCheckResult
  (
    IReadOnlyList<ConformanceViolation> violations,
    IReadOnlyList<UnclaimedNameFinding> unclaimedNames,
    IReadOnlyList<MissingProject> missingProjects,
    IReadOnlyList<ProjectReadFailure> projectFailures,
    IReadOnlyList<UnresolvedReference> unresolvedReferences
  )
    : this(violations, unclaimedNames, missingProjects, projectFailures, unresolvedReferences, [])
  {
  }

  /// <summary>
  /// Creates a result and builds <see cref="FailureMessage"/> from the errors.
  /// </summary>
  /// <param name="violations">Refused edges, in the order the solution's edges were read.</param>
  /// <param name="unclaimedNames">Observed names no package claims, in first-seen order.</param>
  /// <param name="missingProjects">Projects the solution names that are not on disk.</param>
  /// <param name="projectFailures">Projects that failed to load or compiled with errors.</param>
  /// <param name="unresolvedReferences">Assembly names and reference includes with unresolved properties.</param>
  /// <param name="unlistedProjects">Project files under the solution's directory that the solution does not list.</param>
  /// <exception cref="ArgumentNullException">Thrown when a parameter is null.</exception>
  public ConformanceCheckResult
  (
    IReadOnlyList<ConformanceViolation> violations,
    IReadOnlyList<UnclaimedNameFinding> unclaimedNames,
    IReadOnlyList<MissingProject> missingProjects,
    IReadOnlyList<ProjectReadFailure> projectFailures,
    IReadOnlyList<UnresolvedReference> unresolvedReferences,
    IReadOnlyList<UnlistedProjectFinding> unlistedProjects
  )
    : this(violations, unclaimedNames, missingProjects, projectFailures, unresolvedReferences, unlistedProjects, [])
  {
  }

  internal ConformanceCheckResult
  (
    IReadOnlyList<ConformanceViolation> violations,
    IReadOnlyList<UnclaimedNameFinding> unclaimedNames,
    IReadOnlyList<MissingProject> missingProjects,
    IReadOnlyList<ProjectReadFailure> projectFailures,
    IReadOnlyList<UnresolvedReference> unresolvedReferences,
    IReadOnlyList<UnlistedProjectFinding> unlistedProjects,
    IReadOnlyList<ObservedEdge> unresolvedProjectEdges
  )
  {
    ArgumentNullException.ThrowIfNull(violations);
    ArgumentNullException.ThrowIfNull(unclaimedNames);
    ArgumentNullException.ThrowIfNull(missingProjects);
    ArgumentNullException.ThrowIfNull(projectFailures);
    ArgumentNullException.ThrowIfNull(unresolvedReferences);
    ArgumentNullException.ThrowIfNull(unlistedProjects);
    Violations = violations;
    UnclaimedNames = unclaimedNames;
    MissingProjects = missingProjects;
    ProjectFailures = projectFailures;
    UnresolvedReferences = unresolvedReferences;
    UnlistedProjects = unlistedProjects;
    UnresolvedProjectEdges = unresolvedProjectEdges;
    FailureMessage = BuildFailureMessage
    (
      violations,
      unclaimedNames,
      missingProjects,
      projectFailures,
      unresolvedReferences,
      unlistedProjects,
      unresolvedProjectEdges
    );
  }

  /// <summary>Project references whose target is missing, unreadable, or outside the project set.</summary>
  public IReadOnlyList<ObservedEdge> UnresolvedProjectEdges { get; }

  /// <summary>Refused edges, in the order the solution's edges were read.</summary>
  public IReadOnlyList<ConformanceViolation> Violations { get; }

  /// <summary>Observed names no package claims, in first-seen order. Each says whether it is an error.</summary>
  public IReadOnlyList<UnclaimedNameFinding> UnclaimedNames { get; }

  /// <summary>Projects the input names that are not on disk.</summary>
  public IReadOnlyList<MissingProject> MissingProjects { get; }

  /// <summary>Projects that failed to load or compiled with errors.</summary>
  public IReadOnlyList<ProjectReadFailure> ProjectFailures { get; }

  /// <summary>
  /// Assembly names and reference includes with unresolved properties.
  /// An unresolved assembly name or project include fails the check. A package include is reported here and does not.
  /// </summary>
  public IReadOnlyList<UnresolvedReference> UnresolvedReferences { get; }

  /// <summary>
  /// Project files under the solution's directory that the solution does not list, in path order.
  /// Each says whether it is an error. Empty when the input was a project or a directory with no solution.
  /// </summary>
  public IReadOnlyList<UnlistedProjectFinding> UnlistedProjects { get; }

  /// <summary>
  /// The errors, one per line. A violation is <c>{from} -&gt; {to} refused by {rule} at {file}:{line}</c>.
  /// Empty when <see cref="HasErrors"/> is <see langword="false"/>.
  /// </summary>
  public string FailureMessage { get; }

  /// <summary>
  /// Whether the check failed. Unclaimed names and unlisted projects count only when they are errors.
  /// Missing projects, load or compilation failures, unresolved assembly names, and unresolved project includes always count.
  /// So does a project reference whose target is missing, unreadable, or outside the project set.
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
    IReadOnlyList<ProjectReadFailure> projectFailures,
    IReadOnlyList<UnresolvedReference> unresolvedReferences,
    IReadOnlyList<UnlistedProjectFinding> unlistedProjects,
    IReadOnlyList<ObservedEdge> unresolvedProjectEdges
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

    foreach (UnlistedProjectFinding unlisted in unlistedProjects)
    {
      if (unlisted.IsError)
      {
        lines.Add(unlisted.Message);
      }
    }

    foreach (MissingProject missing in missingProjects)
    {
      lines.Add($"Missing project '{missing.Path}' at {missing.File}:{missing.Line}");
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

    foreach (UnresolvedReference reference in unresolvedReferences)
    {
      if (reference.Kind == UnresolvedReferenceKind.AssemblyName)
      {
        lines.Add($"Unresolved assembly name '{reference.Include}' at {reference.File}:{reference.Line}");
        continue;
      }

      if (reference.Kind != UnresolvedReferenceKind.Project) continue;
      lines.Add($"Unresolved project reference '{reference.Include}' at {reference.File}:{reference.Line}");
    }

    foreach (ObservedEdge edge in unresolvedProjectEdges)
    {
      lines.Add($"Project reference {edge.From} -> {edge.To} at {edge.Evidence.File}:{edge.Evidence.Line} cannot be judged because the target is missing, unreadable, or outside the project set.");
    }

    return string.Join('\n', lines);
  }
}
