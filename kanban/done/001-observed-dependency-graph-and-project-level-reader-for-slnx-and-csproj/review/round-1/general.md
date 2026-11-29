# Round 1 — general
**Date:** 2026-11-29
**Scope reviewed:** `git diff master...HEAD` (all 44 files), the task.md record, the fixtures, and the call sites inside `source/timewarp-muundo/`.

## Summary

The change adds `TimeWarp.Muundo` with an immutable `ObservedGraph`, an XML-based `SolutionReader`
that follows `Directory.Build.props`/`.targets` and resolvable `Import`s, and source-only detection
from `obj/project.assets.json`. The code is clean, ordered, and covers the acceptance list in the
Goal restatement. The Goal restatement matches the task, so there is no misread. Two defects: the
package icon that was added is a placeholder, and the recorded gates leave out `./bin/dev test`,
which the task names. The remaining items are robustness, API-doc, and polish points.

## Issues

### Issue 1 — Severity: bug
- File: assets/logo.png:1
- Description: The added `assets/logo.png` is a 258-byte, 128×128 solid-yellow square. `source/Directory.Build.props` packs it as `PackageIcon`, so the next pack ships a blank yellow icon as the NuGet icon. Every sibling TimeWarp repo checked (`timewarp-amuru`, `timewarp-architecture`, `timewarp-build-tasks`, `timewarp-builder`, `Roslynk`) carries the same 4778-byte org logo at `assets/logo.png`.
- Suggestion: Replace it with the org logo (the 4778-byte `assets/logo.png` that the sibling repos share).
- Status: open

### Issue 2 — Severity: bug
- File: kanban/in-progress/001-observed-dependency-graph-and-project-level-reader-for-slnx-and-csproj/task.md:109
- Description: Requirements say "`./bin/dev build`, `./bin/dev test`, `ganda repo audit` pass." The recorded gates list `./bin/dev build`, `ganda repo audit`, and `dotnet run --file tests/timewarp-muundo-tests/solution-reader.read.cs`, which is the standalone runfile path (`#if !JARIBU_MULTI`). `./bin/dev test` runs `dotnet test -c Release` from the repo root against the test project. That build defines `JARIBU_MULTI`, uses `TimeWarp.Jaribu.TestingPlatform`, and is the path CI's `workflow` command runs. No record shows that this path discovers and passes the 7 tests.
- Suggestion: Run `./bin/dev test` and record the outcome and test count under `## Results` Gates.
- Status: open

### Issue 3 — Severity: suggestion
- File: source/timewarp-muundo/solution-reader.cs:224
- Description: A solution that has two project files with the same file name makes `Read` throw. If they are in different folders, `GraphAccumulator.AddNode` throws `InvalidOperationException` ("names 'x' in two folders"). If they share a folder (or neither has one), both write edges from the same `From`. Any reference they share, such as every package from the root `Directory.Build.props`, then makes `ObservedGraph`'s constructor throw `ArgumentException: Duplicate PackageReference edge`, which does not point at the cause. The same thing happens when a `.slnx` lists one path twice. A scan of every `TimeWarpEngineering/*/master/*.slnx` on this machine found no duplicate project names, so no org repo hits this today.
- Suggestion: In `Read`, detect a second solution entry with a name already seen and fail with one clear message that names both paths. Do not let it reach the graph constructor. An entry with the same path can be skipped.
- Status: open

### Issue 4 — Severity: suggestion
- File: source/timewarp-muundo/observed-graph.cs:262
- Description: The task says a source-only package edge must not be treated as an ordinary reference by "a rule or a picture". `NamePairs`, the projection the task describes as `PackageConformance.Check`'s input, includes `SourcePackage` edges with the kind dropped. Neither the XML doc nor the readme says so, so a caller that passes `NamePairs` straight to Check treats a merge as an ordinary reference.
- Suggestion: Say on `NamePairs` (XML doc) and in the readme that it covers every edge kind, `SourcePackage` included, and that a caller that must leave them out filters `Edges` by `Kind` first. Adding a kind-filtered projection would also work.
- Status: open

### Issue 5 — Severity: nit
- File: Directory.Packages.props:7
- Description: The product's central package file now carries `PackageVersion` entries for the fake fixture ids `From.Props`, `Normal.Library`, `Source.Only`, and `Content.Files`. The reader never reads `Directory.Packages.props`, and nothing restores the fixtures. The Session note does not say which tool needed the entries.
- Suggestion: If no audit requires them, put a `Directory.Packages.props` under `tests/timewarp-muundo-tests/fixtures/` (or one per fixture) so the fake ids stay out of the product's file. If an audit does require them, say which one in the Session note.
- Status: open

### Issue 6 — Severity: nit
- File: glossary.md:19
- Description: `NuGet` is in the Acronyms table but is not an acronym.
- Suggestion: Move the row to the Terms table.
- Status: open

### Issue 7 — Severity: nit
- File: tests/timewarp-muundo-tests/solution-reader.read.cs:105
- Description: No test covers the `PackageAbsent` reason (an assets file is present but has no entry for the package) or `AssetsFileUnreadable`. No test covers the duplicate-declaration rule in the `solution-reader.cs` Design region (the evidence that sorts first by file, then line, wins).
- Suggestion: Add a package without an assets entry to the `source-package` fixture, and add a fixture where one reference is in both the csproj and `Directory.Build.props`, then assert which evidence wins.
- Status: open

## Checked and fine

- Goal restatement vs task: it matches; no misread.
- No reference to Ramani, Pele, or Roslyn (`timewarp-muundo.csproj` has no references).
- `GetPathOfFileAbove(file, start)` resolution includes the start directory, which matches MSBuild. The `tests/Directory.Build.props` → root props → `msbuild/repository.props` chain resolves.
- Source-only marker: the local `timewarp.nuru.devcli/4.0.0-beta.18` package has `content/` and `build/` and no `lib/`, which matches the Notes.
- Ordering: nodes by (name ordinal, kind), edges by (from, to, kind). Result lists are sorted and de-duplicated.
- Files are under 500 lines, kebab-case file names, Purpose/Design regions, and no underscore fields.
