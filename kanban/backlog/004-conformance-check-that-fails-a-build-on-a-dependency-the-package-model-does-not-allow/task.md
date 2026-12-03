# Conformance check that fails a build on a dependency the package model does not allow

## Description

Join the two halves. A Ramani package model (timewarp-ramani 038) declares which
dependencies are allowed. Muundo (tasks 001 and 002) reports which exist. This task runs
`PackageConformance.Check` over a real solution and fails when the code crosses an edge the
model does not allow, naming the file and line.

`TimeWarp.Ramani.Packages` shipped in Ramani 1.0.0-beta.27 (timewarp-ramani 038), on the
org GitHub Packages feed.

## Depends on

- 001
- 002

## Requirements

- Decide where the check lives and record it in Notes. Proposed: a package
  `TimeWarp.Muundo.Conformance` in this repo that references `TimeWarp.Muundo`,
  `TimeWarp.Muundo.Roslyn`, and `TimeWarp.Ramani.Packages`. The core packages keep no
  Ramani reference.
- Decide how a repo runs it and record it in Notes: a test helper a repo calls from its own
  test project (it already compiles the model), a dev CLI command, or a `ganda repo audit`
  check. Start with the test helper. An audit check is a later timewarp-ganda task.
- The call takes a `PackageModelDefinition` and a solution path. It maps each observed node
  to a package by bound name (assembly or namespace), runs `Check`, and returns violations
  with Muundo's evidence attached.
- A failure message lists each violation as: from package, to package, the rule that
  refuses it, file and line.
- An observed name no package claims is a warning by default and an error by option.
- Example: this repo declares its own package model and checks itself in its tests.
- `./bin/dev build`, `./bin/dev test`, `ganda repo audit` pass.

## Checklist

- [x] timewarp-ramani 038 released (`TimeWarp.Ramani.Packages` 1.0.0-beta.27)
- [ ] Home and run-mode decisions recorded
- [ ] Mapping from observed nodes to packages
- [ ] Violation report with evidence
- [ ] Self-check of this repo
- [ ] PR open, CI green

## Session

- Created: 42c7c3e9-51a4-407c-89bb-8addc120b167 (2026-11-28), filed from a timewarp-pele session

## Notes

- Groomed 2026-12-03: blocker cleared, moved to to-do.
- Later, not filed: restate timewarp-architecture TWA0009 (slice isolation) as a package
  model checked this way; a `ganda repo audit` check.
