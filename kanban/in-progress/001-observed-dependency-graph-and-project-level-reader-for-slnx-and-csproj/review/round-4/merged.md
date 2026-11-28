# Round 4 — merged findings
**Date:** 2026-11-29
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 2 | 0 |
| suggestion | 0 | 3 | 0 |
| nit | 0 | 3 | 1 |

## Issues

### M9 — Severity: suggestion — Status: fixed
- File: source/timewarp-muundo/solution-reader.cs:79
- Description: An `Include` that still held an MSBuild property became a node named with the literal expression, and a package edge got the wrong reason, `PackageAbsent`.
- Source: general (round 3)
- Disposition notes: Fixed in 0d59714. A node name that contains `$(` is left off the graph and listed on `SolutionReadResult.UnresolvedReferences` with its kind, include, file, and line. A project whose file name is literal (`$(SourceDirectory)x/x.csproj`) keeps its edge. The `unresolved` fixture and `PropertyInclude_Should_StayOffTheGraphAndBeReported` cover a package include, a bare project property, and a property directory. The readme, the Design regions, and the Notes record the rule. Verified in round 4.

### M1–M7 — Status: fixed (carried)
- Round 1 IDs, fixed in ec3db76 and verified in round 2. 0d59714 does not reopen any of them. See `review/round-2/merged.md`.

### M8 — Severity: nit — Status: wontfix (carried)
- File: tests/timewarp-muundo-tests/solution-reader.read.cs:106
- Description: No test checks that resolved packages stay off `UnknownPackageKinds`.
- Disposition notes: wontfix from round 2, decided by the review oracle. The rationale still holds. 0d59714 adds `UnknownPackageKinds.ShouldBeEmpty()` on the unresolved fixture. That checks the reader never classifies a property include.

## Duplicates / conflicts

- Single reviewer; nothing to collapse. M1–M9 keep their IDs. No new findings.

## Evidence

- No screenshots were listed under `evidence/` for this task.
