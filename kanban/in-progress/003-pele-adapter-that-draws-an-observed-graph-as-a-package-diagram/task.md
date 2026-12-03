# Pele adapter that draws an observed graph as a package diagram

## Description

Turn an `ObservedGraph` (task 001) into the model TimeWarp.Pele's package diagram renderer
takes, so what the code references can be seen as a picture. The same Pele renderer draws
the declared rules from Ramani; this adapter supplies the observed side.

The renderer is Pele's own (upstream Pele and Mermaid have no package diagram). It shipped
in `TimeWarp.Pele` 1.0.0-beta.4 (timewarp-pele 048), namespace `TimeWarp.Pele.Diagrams.Package`.

## Depends on

- 001

## Requirements

- New project `source/timewarp-muundo-pele`, package `TimeWarp.Muundo.Pele`, referencing
  `TimeWarp.Muundo` and `TimeWarp.Pele`. Same layout as `timewarp-ramani-classes-pele` in
  timewarp-ramani.
- Nodes become packages, nested by parent. Edges become dependency arrows, styled by kind.
- An overload takes a set of violating (from, to) pairs and marks those edges, so the
  result of `PackageConformance.Check` (timewarp-ramani 038) can be drawn over the observed
  graph. The adapter takes plain pairs and does not reference Ramani.
- Options: leave out NuGet package nodes; collapse namespaces below a depth.
- Tests compare the SVG for the task 001 fixture solutions against committed files.
- `./bin/dev build`, `./bin/dev test`, `ganda repo audit` pass.

## Goal (implementer restatement)

Ship a packable `source/timewarp-muundo-pele` project (`TimeWarp.Muundo.Pele`) that turns an
`ObservedGraph` into the package diagram TimeWarp.Pele 1.0.0-beta.4 draws. The core library
stays free of Pele and Ramani. The adapter takes plain `(from, to)` pairs and does not
reference Ramani.

Acceptance criteria:

- The project references `TimeWarp.Muundo` and `TimeWarp.Pele`, in the same packable shape as
  `timewarp-ramani-classes-pele` (net11.0, AOT analyzers, a central package pin).
- Each node becomes a package. A namespace sits inside the package named by its dotted parent.
  A project sits inside the solution-folder chain named by its parent. A parent that is not
  already a node is added, because Pele rejects a parent id that names no package.
- Each edge becomes a dependency arrow, styled by Muundo's edge kind (mapping in Notes).
  The arrow is observed. An overload takes `ObservedNamePair` values and draws each matching
  edge as a violation.
- `OmitPackageNodes` drops NuGet package nodes and the edges that end at them.
  `NamespaceDepth` draws a namespace deeper than that many segments as the ancestor at that
  depth, and drops an edge whose two ends become the same package.
- Tests render the task 001 fixture solutions that `SolutionReader` can read and compare the
  SVG to committed files.
- `./bin/dev build` and `ganda repo audit` pass, and each new test file passes on its own.

## Checklist

- [x] Pele package diagram renderer released (timewarp-pele 048, `TimeWarp.Pele` 1.0.0-beta.4)
- [x] Adapter project
- [x] Violation overlay
- [x] Options
- [x] SVG fixture tests
- [ ] PR open, CI green

## Session

- Created: 42c7c3e9-51a4-407c-89bb-8addc120b167 (2026-11-28), filed from a timewarp-pele session
- Implementer: grok (2026-12-03). Merged origin/master so the adapter builds on the conformance reader and the GitHub Packages feed. Bumped the central `TimeWarp.SourceGenerators` pin from 1.0.0-beta.17 to 1.0.0-beta.18 so `package-pin-currency` passes.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T04:13:20Z

## Results

`TimeWarp.Muundo.Pele` turns an `ObservedGraph` into a Pele `PackageDiagram` and renders it to SVG. `ObservedPackageDiagram.ToDiagram` and `Render` take the graph, an optional `PackageDiagramOptions`, and an optional set of `ObservedNamePair` violations. The adapter does not reference Ramani.

Nesting follows the node parent: a namespace sits in the package named by its dotted parent, and a project sits in the solution-folder chain (`source`, then `source/app`). A parent that is not already a node is added, because Pele rejects a missing parent id. An id is the node name when that name is unique; a collision is prefixed `project:`, `package:`, `namespace:`, or `folder:`. `OmitPackageNodes` drops NuGet package nodes and edges that end at them. `NamespaceDepth` draws a deeper namespace as the ancestor at that depth and drops an edge whose ends collapse to the same package. A depth below 1 throws. Kind mapping is in Notes. Edges are `Observed`; a pair that matches an edge marks it `Violation`. A pair that matches no edge adds nothing.

`TimeWarp.Pele` 1.0.0-beta.4 is pinned centrally and restored from the private `github-timewarp` feed. The package readme section shows the `Render` call.

### How to validate

Smoke: from this worktree, `./bin/dev build`, then

```bash
dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.to-diagram.cs
dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.render.cs
```

Expect: the build reports 0 warnings and 0 errors. The mapping runfile reports 14 passed (nesting, kind mapping, violation overlay, omit-packages, namespace depth, id collision, and the depth and null throws). The render runfile reports 9 passed and leaves no `*.received.svg` beside the committed snapshots.

Gates:

- `./bin/dev build` — passed, 0 warnings, 0 errors (re-run after the SourceGenerators pin bump).
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.to-diagram.cs` — 14 passed.
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.render.cs` — 9 passed.
- `ganda repo audit` — failed once on `package-pin-currency` (`TimeWarp.SourceGenerators` 1.0.0-beta.17 behind 1.0.0-beta.18). After the pin bump and rebuild: passed, 44 passed, 0 failed, 2 warnings (`ci-code-coverage`, `vscode-window-icon`).

`./bin/dev test` takes no file arguments in this repo, so the two runfiles were run with `dotnet run --file`. CI runs the full suite.

Evidence boundaries: Proved none. Empirical checks are the two runfiles and the build. Trusted assumptions are the Pele package renderer and the .NET SDK. Out of scope: drawing Ramani's declared rules, and `PackageConformance` itself.

## Notes

- The Requirements were written against the shape discussed 2026-11-28, and the released
  model matches it: `PackageDiagram` holds `PackageNode` (`Id`, `Label`, `ParentId` for
  nesting) and `PackageEdge` (`FromId`, `ToId`, `Kind`, `Status`). `PackageEdgeStatus` is
  `Allowed`, `Observed`, `Violation`: observed edges use `Observed`, the violation overlay
  uses `Violation`.
- `PackageEdgeKind` is the UML set (`Dependency`, `Import`, `Access`, `Merge`), not Muundo's
  edge kinds. Mapping: `ProjectReference` → `Dependency` (one project depends on another),
  `PackageReference` → `Import` (the package's public surface is imported),
  `NamespaceUse` → `Access` (a type use is a private access of names),
  `SourcePackage` → `Merge` (the package's source is compiled into the receiver; UML merge
  points from the receiver to the merged package, which is the direction Muundo records).
  Every edge is `Observed` unless a violation pair names it, and then it is `Violation`.
- Groomed 2026-12-03: blocker cleared, moved to to-do.
