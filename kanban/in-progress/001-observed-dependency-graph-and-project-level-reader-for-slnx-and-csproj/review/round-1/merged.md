# Round 1 — merged findings
**Date:** 2026-11-29
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 2 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 3 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: open
- File: assets/logo.png:1
- Description: The new package icon is a 258-byte, 128×128 solid-yellow placeholder. `source/Directory.Build.props` packs it as `PackageIcon`. The sibling TimeWarp repos share a 4778-byte org logo.
- Suggestion: Replace it with the org `assets/logo.png`.
- Source: general
- Disposition notes:

### M2 — Severity: bug — Status: open
- File: kanban/in-progress/001-observed-dependency-graph-and-project-level-reader-for-slnx-and-csproj/task.md:109
- Description: The task requires `./bin/dev test` to pass. The recorded gates show only the standalone runfile run (`#if !JARIBU_MULTI`), not the `dotnet test` + `JARIBU_MULTI` + TestingPlatform path that `./bin/dev test` and CI use.
- Suggestion: Run `./bin/dev test` and record the result and test count under Results Gates.
- Source: general
- Disposition notes:

### M3 — Severity: suggestion — Status: open
- File: source/timewarp-muundo/solution-reader.cs:224
- Description: Two solution projects with the same file name, or one path listed twice, make `Read` throw. The error is either `InvalidOperationException` or a misleading `ArgumentException: Duplicate ... edge` from the `ObservedGraph` constructor. No org `.slnx` hits this today.
- Suggestion: Detect a repeated project name in `Read` and fail with one clear message that names both paths. Skip an entry whose path is a repeat.
- Source: general
- Disposition notes:

### M4 — Severity: suggestion — Status: open
- File: source/timewarp-muundo/observed-graph.cs:262
- Description: `NamePairs` includes `SourcePackage` edges with the kind dropped. Nothing says so, so a conformance caller can treat a merge as an ordinary reference.
- Suggestion: Document on `NamePairs` and in the readme that every edge kind is included and that a caller filters `Edges` by `Kind` first when it must leave source packages out. A kind-filtered projection would also work.
- Source: general
- Disposition notes:

### M5 — Severity: nit — Status: open
- File: Directory.Packages.props:7
- Description: The fake fixture ids (`From.Props`, `Normal.Library`, `Source.Only`, `Content.Files`) are in the product's central package file, and no tool is named as needing them.
- Suggestion: Give the fixtures their own `Directory.Packages.props`, or name in the Session note the audit that requires the root entries.
- Source: general
- Disposition notes:

### M6 — Severity: nit — Status: open
- File: glossary.md:19
- Description: `NuGet` is listed as an acronym.
- Suggestion: Move the row to Terms.
- Source: general
- Disposition notes:

### M7 — Severity: nit — Status: open
- File: tests/timewarp-muundo-tests/solution-reader.read.cs:105
- Description: No test covers the `PackageAbsent` or `AssetsFileUnreadable` reasons, or the rule that the first evidence by file, then line, wins for a reference declared twice.
- Suggestion: Extend the `source-package` fixture and add a fixture that declares one reference twice.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- Single reviewer; nothing to collapse.

## Evidence

- No screenshots were listed under `evidence/` for this task.
- Viewed `assets/logo.png` (the product asset behind M1): a plain yellow 128×128 square, compared by size against `assets/logo.png` in five sibling org repos.

## Targeted commands

- `for s in .../TimeWarpEngineering/*/master/*.slnx; …uniq -d` was a read-only scan for duplicate project file names in org solutions, to size M3 under the primary-consumer rule. It found none.
- No build, test, audit, or hook was run.
