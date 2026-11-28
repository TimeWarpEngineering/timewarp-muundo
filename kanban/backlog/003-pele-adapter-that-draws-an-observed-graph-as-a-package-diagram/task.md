# Pele adapter that draws an observed graph as a package diagram

## Description

Turn an `ObservedGraph` (task 001) into the model TimeWarp.Pele's package diagram renderer
takes, so what the code references can be seen as a picture. The same Pele renderer draws
the declared rules from Ramani; this adapter supplies the observed side.

Blocked: TimeWarp.Pele has no package diagram renderer. Upstream Pele and Mermaid have no
package diagram, so it is a renderer of Pele's own, and no task for it exists in
timewarp-pele yet. This card waits for that renderer to ship in a Pele release.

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

- [ ] Pele package diagram renderer released (timewarp-pele, not filed yet)
- [ ] Adapter project
- [ ] Violation overlay
- [ ] Options
- [ ] SVG fixture tests
- [ ] PR open, CI green

## Session

- Created: 42c7c3e9-51a4-407c-89bb-8addc120b167 (2026-11-28), filed from a timewarp-pele session

## Notes

- Rewrite the Requirements against the real Pele model once the renderer exists. They are
  written here against the shape discussed 2026-11-28: nodes, nesting, and edges with a
  status that picks the styling.
