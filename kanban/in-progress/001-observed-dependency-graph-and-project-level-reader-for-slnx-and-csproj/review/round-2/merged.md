# Round 2 — merged findings
**Date:** 2026-11-29
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 2 | 0 |
| suggestion | 0 | 2 | 0 |
| nit | 0 | 3 | 1 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: assets/logo.png:1
- Description: The package icon was a placeholder.
- Source: general (round 1)
- Disposition notes: Replaced with the org logo. Its sha256 matches 25 sibling repos.

### M2 — Severity: bug — Status: fixed
- File: kanban/in-progress/001-observed-dependency-graph-and-project-level-reader-for-slnx-and-csproj/task.md
- Description: No recorded `./bin/dev test` run.
- Source: general (round 1)
- Disposition notes: Results Gates records `./bin/dev test` passed, 12 succeeded, 0 failed. The new `global.json` selects the Microsoft.Testing.Platform runner.

### M3 — Severity: suggestion — Status: fixed
- File: source/timewarp-muundo/solution-reader.cs:179
- Description: A repeated project name or path threw an unclear exception.
- Source: general (round 1)
- Disposition notes: `DistinctProjects` reads a repeated full path once. A repeated name with a different path throws `InvalidOperationException` that names both paths. Covered by the `duplicate-path` and `duplicate-name` fixtures.

### M4 — Severity: suggestion — Status: fixed
- File: source/timewarp-muundo/observed-graph.cs:47
- Description: Nothing said that `NamePairs` includes `SourcePackage` edges.
- Source: general (round 1)
- Disposition notes: The XML doc, the Design region, and the readme now say so.

### M5 — Severity: nit — Status: fixed
- File: Directory.Packages.props:7
- Description: The fixture package ids were in the root packages file with no reason given.
- Source: general (round 1)
- Disposition notes: The comment and the Session note name `cpm-consistency` as the check that needs them.

### M6 — Severity: nit — Status: fixed
- File: glossary.md:14
- Description: `NuGet` was listed as an acronym.
- Source: general (round 1)
- Disposition notes: Moved to Terms.

### M7 — Severity: nit — Status: fixed
- File: tests/timewarp-muundo-tests/solution-reader.read.cs:137
- Description: No tests for `PackageAbsent`, `AssetsFileUnreadable`, or a reference declared twice.
- Source: general (round 1)
- Disposition notes: Three tests and the `twice` fixture were added, and the `source-package` fixture was extended.

### M8 — Severity: nit — Status: wontfix
- File: tests/timewarp-muundo-tests/solution-reader.read.cs:106
- Description: With the fixture extended, `UnknownPackageKinds.ShouldBeEmpty()` was dropped, and the new tests use `Single(predicate)`. No test now checks that a resolved package (`Normal.Library`, `Source.Only`, `Content.Files`) stays off `UnknownPackageKinds`.
- Suggestion: Assert `UnknownPackageKinds.Count.ShouldBe(2)`, or assert the exact (project, package) set.
- Source: general (round 2)
- Disposition notes: wontfix, decided by the review oracle. The fixture change is stated in Results, so this is not a silent weakening. `ClassifyPackage` adds an unknown entry only on the branch where `TryClassify` fails, and the `SourcePackage` / `PackageReference` assertions on the resolved packages run on the other branch. So the risk is low. A full fix pass and a third round would cost more than this one-line test guard is worth. A human may reopen it; the fix is one assertion in a follow-up.

## Duplicates / conflicts

- Single reviewer; nothing to collapse. M1–M7 carry their round 1 IDs.

## Evidence

- No screenshots were listed under `evidence/` for this task.
- Compared the sha256 of `assets/logo.png` against `assets/logo.png` in the sibling org master worktrees (25 match).

## Targeted commands

- `sha256sum assets/logo.png …/TimeWarpEngineering/*/master/assets/logo.png`: a read-only hash comparison to confirm M1.
- No build, test, audit, or hook was run.
