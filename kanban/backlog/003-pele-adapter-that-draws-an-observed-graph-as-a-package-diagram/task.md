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

## Checklist

- [x] Pele package diagram renderer released (timewarp-pele 048, `TimeWarp.Pele` 1.0.0-beta.4)
- [ ] Adapter project
- [ ] Violation overlay
- [ ] Options
- [ ] SVG fixture tests
- [ ] PR open, CI green

## Session

- Created: 42c7c3e9-51a4-407c-89bb-8addc120b167 (2026-11-28), filed from a timewarp-pele session

## Notes

- The Requirements were written against the shape discussed 2026-11-28, and the released
  model matches it: `PackageDiagram` holds `PackageNode` (`Id`, `Label`, `ParentId` for
  nesting) and `PackageEdge` (`FromId`, `ToId`, `Kind`, `Status`). `PackageEdgeStatus` is
  `Allowed`, `Observed`, `Violation`: observed edges use `Observed`, the violation overlay
  uses `Violation`.
- `PackageEdgeKind` is the UML set (`Dependency`, `Import`, `Access`, `Merge`), not Muundo's
  edge kinds. Map Muundo kinds onto it and record the mapping here.
- Groomed 2026-12-03: blocker cleared, moved to to-do.
