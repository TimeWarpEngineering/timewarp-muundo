# Round 2 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 4 | 0 |
| nit | 0 | 3 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: kanban/in-progress/004-conformance-check-that-fails-a-build-on-a-dependency-the-package-model-does-not-allow/task.md:76
- Description: `./bin/dev test` had no record in `## Results`.
- Source: general (round 1)
- Disposition notes: `### How to validate` records `./bin/dev test` passed, 35 succeeded across conformance (9), roslyn (12), and core (14). Acceptance restored.

### M2 — Severity: suggestion — Status: fixed
- File: source/timewarp-muundo-conformance/solution-conformance.cs:134
- Description: Namespace edges ignored `SourcePackageId`.
- Source: general (round 1)
- Disposition notes: Mapped to `ObservedDependencyKind.SourcePackage`; fixture `source-package` proves PK011 under Depends and clean under Merge.

### M3 — Severity: suggestion — Status: fixed
- File: source/timewarp-muundo-conformance/conformance-check-result.cs:142
- Description: Unresolved includes were dropped from the result.
- Source: general (round 1)
- Disposition notes: Carried on `UnresolvedReferences`; a project include is an error, a package include is reported only. Fixture `unresolved` covers both.

### M4 — Severity: suggestion — Status: fixed
- File: source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj:9
- Description: nuget.org listing with a GitHub-only dependency was undecided.
- Source: general (round 1)
- Disposition notes: Decision recorded in Notes (Publish) and in a csproj comment: not a nuget.org package. The current workflow does not pack or push.

### M5 — Severity: suggestion — Status: fixed
- File: tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs:161
- Description: No test for a missing or failed project.
- Source: general (round 1)
- Disposition notes: Fixtures `missing` and `failed` with tests.

### M6 — Severity: nit — Status: fixed
- File: source/timewarp-muundo-conformance/assembly-names.cs:77
- Description: Ancestor conditions and `Target`/`When`/`Otherwise` were not checked.
- Source: general (round 1)
- Disposition notes: `IsConditional` walks ancestors; fixture `conditional` covers all three.

### M7 — Severity: nit — Status: fixed
- File: source/timewarp-muundo/solution-reader.cs:68
- Description: Duplicated solution resolution.
- Source: general (round 1)
- Disposition notes: `SolutionReader.Resolve` is public and reused; private copy removed; resolve test added.

### M8 — Severity: nit — Status: fixed
- File: tools/dev-cli/dev.cs:35
- Description: `gh auth token` spawned on every invocation.
- Source: general (round 1)
- Disposition notes: Gated on `CommandRestores(args)`.

## New findings

None.

## Duplicates / conflicts

- None; single reviewer.
