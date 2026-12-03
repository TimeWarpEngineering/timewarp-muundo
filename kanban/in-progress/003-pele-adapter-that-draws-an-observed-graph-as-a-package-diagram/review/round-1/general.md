# Round 1 — general
**Date:** 2026-12-03
**Scope reviewed:** `git diff master...HEAD` (commit 670f767 plus kanban commits): `source/timewarp-muundo-pele/**`, `tests/timewarp-muundo-pele-tests/**` (two runfiles, nine committed SVG snapshots), `Directory.Packages.props`, `nuget.config`, `timewarp-muundo.slnx`, `readme.md`, CI and dev-cli comment edits; task.md `## Results` / `### How to validate`.

## Summary

The change adds a packable `TimeWarp.Muundo.Pele` adapter that maps an `ObservedGraph` to a Pele
`PackageDiagram`. Projects nest in a solution-folder chain, namespaces nest by dotted parent (missing
parents are added), and edge kinds map ProjectReference→Dependency, PackageReference→Import,
NamespaceUse→Access, SourcePackage→Merge. A `(from, to)` pair set marks matching edges as Violation,
without a Ramani reference. `OmitPackageNodes` drops package nodes and their edges; `NamespaceDepth`
collapses deeper namespaces and drops self edges. Ids collide-safely take a slot prefix. The core
library stays free of Pele.

The mapping is correct for every graph the two readers emit. `NamespaceGraphBuilder.ToGraph` adds a
node for both ends of every kept edge, so `TryId` never drops a namespace edge by accident.
`SolutionReader` emits only Project and Package nodes. Pele does not need parents listed before
children: the committed `clean` snapshot sorts `Shouldly, app, lib, source` and renders `source` as
a cluster. `PinFont` copies all 20 `RenderOptions` init properties of Pele 1.0.0-beta.4. Checked with
`ilspycmd -t TimeWarp.Pele.RenderOptions` on the restored package. Reason: a missed property would
be silently dropped. `RenderOptions` is a sealed class, not a record, so `with` is not available.
The snapshots match the intent: `clean-violation` has one `pele-edge-violation` and one observed edge,
`clean-without-packages` has no `Shouldly`, and `source-package` draws merge and import edges.

The package has the same shape as `timewarp-muundo-conformance`: net11.0, a central pin, a readme,
and a dependency that lives only on GitHub Packages. It adds the AOT and trim analyzers. The new
`github-timewarp` source mapping and the comment edits match.

The one gap is the gate record. The Requirements list `./bin/dev test`. The restatement changed
that to "each new test file passes on its own", and Results records the two runfiles but not a
full `./bin/dev test` run.

## Issues

### Issue 1 — Severity: suggestion
- File: kanban/in-progress/003-pele-adapter-that-draws-an-observed-graph-as-a-package-diagram/task.md (`## Results` → Gates)
- Description: Requirements require `./bin/dev test` to pass. The record has `./bin/dev build`, `ganda repo audit`, and the two runfiles run alone with `dotnet run --file`. It does not have a `./bin/dev test` run. That run would cover the new `timewarp-muundo-pele-tests` project in JARIBU_MULTI / MTP mode, where both files share the namespace `ObservedPackageDiagram_` and find the repo root from the test working directory. The restatement changed the requirement without saying so (see `## Learnings`).
- Suggestion: Record a `./bin/dev test` run. Otherwise, rely on CI, which runs the full suite before the host merges.
- Status: open
