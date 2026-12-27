#region Purpose
// Violations, unclaimed names, unlisted projects, and read failures from one solution check.
#endregion
#region Design
// A violation line is the shape a test asserts: from package, to package, rule, file, and line.
// Unclaimed names and unlisted projects join that message according to the check options.
// Missing projects, load or compilation failures, and unresolved assembly names or project includes
// always fail the check. So does a project reference whose target is missing, unreadable, or outside
// the project set. Otherwise an edge the check could not judge might look allowed.
// An accepted path that matches no unlisted project always fails the check.
// An unresolved package include stays on the result and out of the failure message: the include
// still contains $( and names no package.
#endregion

namespace TimeWarp.Muundo.Conformance;

/// <summary>
/// What <see cref="SolutionConformance.Check"/> found.
/// </summary>
public sealed class ConformanceCheckResult
{
  internal ConformanceCheckResult
  (
    SolutionReadResult solutionReadResult,
    NamespaceReadResult namespaceReadResult,
    IReadOnlyList<ConformanceViolation> violations,
    IReadOnlyList<UnclaimedNameFinding> unclaimedNames,
    IReadOnlyList<UnlistedProjectFinding> unlistedProjects,
    IReadOnlyList<string> unmatchedPaths,
    IReadOnlyList<UnknownPackageKind> unknownKindErrors
  )
  {
    SolutionReadResult = solutionReadResult;
    NamespaceReadResult = namespaceReadResult;
    Violations = violations;
    UnclaimedNames = unclaimedNames;
    UnlistedProjects = unlistedProjects;
    UnknownKindErrors = unknownKindErrors;
    ProjectFailures = solutionReadResult.ProjectFailures.Concat(namespaceReadResult.ProjectFailures)
      .DistinctBy(projectReadFailure => projectReadFailure.Path, StringComparer.Ordinal)
      .OrderBy(projectReadFailure => projectReadFailure.Project, StringComparer.Ordinal)
      .ThenBy(projectReadFailure => projectReadFailure.Path, StringComparer.Ordinal)
      .ToArray();
    Errors = BuildErrors(unmatchedPaths);
    FailureMessage = string.Join('\n', Errors);
  }

  public SolutionReadResult SolutionReadResult { get; }

  public NamespaceReadResult NamespaceReadResult { get; }

  public IReadOnlyList<UnknownPackageKind> UnknownPackageKinds => SolutionReadResult.UnknownPackageKinds;

  public IReadOnlyList<UnknownPackageKind> UnknownKindErrors { get; }

  /// <summary>Project references whose target is missing, unreadable, or outside the project set.</summary>
  public IReadOnlyList<ObservedEdge> UnresolvedProjectEdges => SolutionReadResult.UnresolvedProjectEdges;

  /// <summary>Refused edges, in the order the solution's edges were read.</summary>
  public IReadOnlyList<ConformanceViolation> Violations { get; }

  /// <summary>Observed names no package claims, in first-seen order. Each says whether it is an error.</summary>
  public IReadOnlyList<UnclaimedNameFinding> UnclaimedNames { get; }

  /// <summary>Projects the input names that are not on disk.</summary>
  public IReadOnlyList<MissingProject> MissingProjects => SolutionReadResult.MissingProjects;

  /// <summary>Projects that failed to load or compiled with errors.</summary>
  public IReadOnlyList<ProjectReadFailure> ProjectFailures { get; }

  /// <summary>
  /// Assembly names and reference includes with unresolved properties.
  /// An unresolved assembly name or project include fails the check. A package include is reported here and does not.
  /// </summary>
  public IReadOnlyList<UnresolvedReference> UnresolvedReferences => SolutionReadResult.UnresolvedReferences;

  /// <summary>
  /// Project files under the solution's directory that the solution does not list, in path order.
  /// Each says whether it is an error. Empty when the input was a project or a directory with no solution.
  /// </summary>
  public IReadOnlyList<UnlistedProjectFinding> UnlistedProjects { get; }

  public IReadOnlyList<string> Errors { get; }

  /// <summary>
  /// The errors, one per line. A violation is <c>{from} -&gt; {to} refused by {rule} at {file}:{line}</c>.
  /// Empty when <see cref="HasErrors"/> is <see langword="false"/>.
  /// </summary>
  public string FailureMessage { get; }

  /// <summary>
  /// Whether the check failed. Unclaimed names and unlisted projects count only when they are errors.
  /// Missing projects, load or compilation failures, unresolved assembly names, and unresolved project includes always count.
  /// So does a project reference whose target is missing, unreadable, or outside the project set.
  /// An accepted path that matches no unlisted project always fails the check.
  /// </summary>
  public bool HasErrors => Errors.Count > 0;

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

  private IReadOnlyList<string> BuildErrors(IReadOnlyList<string> unmatchedPaths)
  {
    List<string> lines = [];
    foreach (ConformanceViolation conformanceViolation in Violations)
    {
      lines.Add(conformanceViolation.Message);
    }

    foreach (UnclaimedNameFinding unclaimedNameFinding in UnclaimedNames)
    {
      if (unclaimedNameFinding.IsError)
      {
        lines.Add(unclaimedNameFinding.Message);
      }
    }

    foreach (UnlistedProjectFinding unlistedProjectFinding in UnlistedProjects)
    {
      if (unlistedProjectFinding.IsError)
      {
        lines.Add(unlistedProjectFinding.Message);
      }
    }

    foreach (string path in unmatchedPaths)
    {
      lines.Add($"Accepted path '{path}' matches no unlisted project.");
    }

    foreach (MissingProject missingProject in MissingProjects)
    {
      lines.Add($"Missing project '{missingProject.Path}' at {missingProject.File}:{missingProject.Line}");
    }

    foreach (ProjectReadFailure projectReadFailure in ProjectFailures)
    {
      if (projectReadFailure.Diagnostics.Count == 0)
      {
        lines.Add($"Project '{projectReadFailure.Project}' at {projectReadFailure.Path} failed.");
        continue;
      }

      foreach (string diagnostic in projectReadFailure.Diagnostics)
      {
        lines.Add($"Project '{projectReadFailure.Project}' at {projectReadFailure.Path} failed: {diagnostic}");
      }
    }

    foreach (UnresolvedReference unresolvedReference in UnresolvedReferences)
    {
      if (unresolvedReference.Kind == UnresolvedReferenceKind.AssemblyName)
      {
        lines.Add($"Unresolved assembly name '{unresolvedReference.Include}' at {unresolvedReference.File}:{unresolvedReference.Line}");
        continue;
      }

      if (unresolvedReference.Kind != UnresolvedReferenceKind.Project) continue;
      lines.Add($"Unresolved project reference '{unresolvedReference.Include}' at {unresolvedReference.File}:{unresolvedReference.Line}");
    }

    foreach (ObservedEdge observedEdge in UnresolvedProjectEdges)
    {
      lines.Add($"Project reference {observedEdge.From} -> {observedEdge.To} at {observedEdge.Evidence.File}:{observedEdge.Evidence.Line} cannot be judged because the target is missing, unreadable, or outside the project set.");
    }

    foreach (UnknownPackageKind unknownPackageKind in UnknownKindErrors)
    {
      lines.Add($"Package reference {unknownPackageKind.Project} -> {unknownPackageKind.PackageId} requires a known package kind. {unknownPackageKind.Reason}");
    }

    return lines.AsReadOnly();
  }
}
