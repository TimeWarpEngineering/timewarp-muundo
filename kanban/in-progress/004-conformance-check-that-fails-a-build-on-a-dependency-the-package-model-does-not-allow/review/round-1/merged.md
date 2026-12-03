# Round 1 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 4 | 0 | 0 |
| nit | 3 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: open
- File: kanban/in-progress/004-conformance-check-that-fails-a-build-on-a-dependency-the-package-model-does-not-allow/task.md:69
- Description: Requirement `./bin/dev test` passes has no record in `## Results`; only a runfile run of the new test file is recorded. The new project's suite mode (`JARIBU_MULTI` under `dotnet test`, whole-solution MSBuild workspace load from inside the test host) and the restore effect of the new `nuget.config` on every existing test project are unproven.
- Suggestion: Run `./bin/dev test`, record per-project results under `### How to validate`, fix what it finds.
- Source: general
- Disposition notes:

### M2 — Severity: suggestion — Status: open
- File: source/timewarp-muundo-conformance/solution-conformance.cs:116
- Description: Namespace edges are always `Reference`; `ObservedEdge.SourcePackageId` is ignored, so a namespace use into a source-only package's namespace is allowed by a Depends while Ramani requires a merge (PK011) for SourcePackage edges.
- Suggestion: Map namespace edges with a non-null `SourcePackageId` to `ObservedDependencyKind.SourcePackage`, or record why not.
- Source: general
- Disposition notes:

### M3 — Severity: suggestion — Status: open
- File: source/timewarp-muundo-conformance/solution-conformance.cs:93
- Description: `SolutionReadResult.UnresolvedReferences` (includes containing `$(`, left off the graph) are dropped from the result, so a forbidden project edge can vanish and the check stays clean, against the stated "a partial read does not look clean" design.
- Suggestion: Surface them on `ConformanceCheckResult` (error for the `Project` kind, or warning with a recorded reason) and cover with a fixture.
- Source: general
- Disposition notes:

### M4 — Severity: suggestion — Status: open
- File: source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj:9
- Description: Conformance is packable and this repo releases to nuget.org, but its dependency `TimeWarp.Ramani.Packages` is GitHub-Packages-only (timewarp-ramani publishes only Ramani, Classes, UseCases to nuget.org). The decision is not recorded.
- Suggestion: Publish Conformance to GitHub Packages only, or record in Notes that the nuget.org listing with a GitHub-only dependency is accepted and why.
- Source: general
- Disposition notes:

### M5 — Severity: suggestion — Status: open
- File: tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs:66
- Description: No test proves that a missing project or a failed project is an error, though the restatement's acceptance names it.
- Suggestion: Add a fixture `.slnx` naming a missing project; assert `HasErrors` and the `Missing project` line.
- Source: general
- Disposition notes:

### M6 — Severity: nit — Status: open
- File: source/timewarp-muundo-conformance/assembly-names.cs:67
- Description: Conditions on ancestors above the parent (`Choose/When`, `Target`) are not checked, so a conditional `AssemblyName` there is read as unconditional.
- Suggestion: Skip when any ancestor carries `Condition` or is a `Target`/`When`/`Otherwise`.
- Source: general
- Disposition notes:

### M7 — Severity: nit — Status: open
- File: source/timewarp-muundo-conformance/assembly-names.cs:90
- Description: `Resolve` duplicates `SolutionReader`'s private solution resolution; drift would make `AssemblyNames` read a different `.slnx` silently.
- Suggestion: Expose the resolved path from Muundo and reuse it, or pin both with a test.
- Source: general
- Disposition notes:

### M8 — Severity: nit — Status: open
- File: tools/dev-cli/dev.cs:34
- Description: `gh auth token` is spawned on every `dev` invocation when the credential variable is unset, including commands that never restore.
- Suggestion: Call it only from restore-running commands, or accept and note the cost.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- None; single reviewer.
