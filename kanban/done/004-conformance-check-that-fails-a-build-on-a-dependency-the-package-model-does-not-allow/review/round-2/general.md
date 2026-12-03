# Round 2 — general
**Date:** 2026-12-03
**Scope reviewed:** fix delta `4a3764d..6a6c4d9` (commits 8e9dd8a, 6a6c4d9), product files and the updated `task.md` record. Re-verified round-1 M1–M8 by reading the diff and `## Results` / `### How to validate`. No build, test, audit, or hook was run.

## Summary

The fix pass addresses every round-1 finding. Namespace edges with a `SourcePackageId` now map to `ObservedDependencyKind.SourcePackage` and a fixture proves PK011 under Depends and a clean result under Merge. Unresolved includes are carried on `ConformanceCheckResult`; a project include fails the check and a package include does not, with a fixture for both. Missing and failed projects have fixtures. `AssemblyNames` skips any conditional ancestor and `Target`/`When`/`Otherwise`, and uses the now-public `SolutionReader.Resolve` (the private copy is gone and `Resolve` has its own test). `./bin/dev` calls `gh auth token` only for restoring commands. `## Results` now records `./bin/dev test` (35 passed across the three test projects). The source-package fixture under `home/.nuget/packages/` is tracked despite the `**/[Pp]ackages/*` ignore rule (`git ls-files` lists it).

## Re-verification of round-1 findings

| ID | Status | Evidence |
|----|--------|----------|
| M1 | fixed | `task.md` `### How to validate`: `./bin/dev test` — 35 succeeded (conformance 9, roslyn 12, core 14). Acceptance now names `./bin/dev test` again. |
| M2 | fixed | `solution-conformance.cs:134` maps `SourcePackageId` to `SourcePackage`; test `SourcePackageNamespace_Should_RequireAMerge`. |
| M3 | fixed | `conformance-check-result.cs` `UnresolvedReferences` + project-kind failure line; test `UnresolvedProjectReference_Should_FailAndLeaveThePackageIncludeAsAWarning`. |
| M4 | fixed | Decision recorded in Notes (Publish) and as a comment in the csproj. The current `workflow` command does not pack or push, so nothing lists Conformance on nuget.org today. |
| M5 | fixed | Tests `MissingProject_Should_FailTheCheck`, `FailedProject_Should_FailTheCheck`. |
| M6 | fixed | `assembly-names.cs` `IsConditional`; test `ConditionalAssemblyName_Should_UseTheProjectFileName` (Target, When, Otherwise). |
| M7 | fixed | `SolutionReader.Resolve` is public and reused; duplicate removed; `Resolve_Should_PreferTheSolutionNamedAfterTheDirectory`. |
| M8 | fixed | `dev.cs` gates `PrepareAsync` on `GitHubPackagesRestore.CommandRestores(args)`. |

## Issues

None new.

## Observations (not findings)

- `CommandRestores` lists `pack`, which this dev CLI does not have (`./bin/dev --help` shows no `pack`), and does not list `benchmark run`, which would restore if the repo ever adds a benchmark (today the list is empty). Both are harmless now; a missing credential only matters on a cold NuGet cache, and the restore output names the 401. Targeted command run: `./bin/dev --help`, to check which commands exist for the M8 fix.
