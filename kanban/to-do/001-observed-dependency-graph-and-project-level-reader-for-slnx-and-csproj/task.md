# Observed dependency graph and project-level reader for slnx and csproj

## Description

TimeWarp.Muundo reads a .NET solution and reports its structure. This first task creates
the library, the type that holds what was observed, and the cheapest reader: project
references from `.slnx` and `.csproj` files.

Why the library exists: a package diagram drawn from the code is a derived view, and the
rules about which dependencies are allowed live in a Ramani package model
(timewarp-ramani 038). Muundo supplies the other half, what the code actually references,
as plain data. Ramani's `PackageConformance.Check` takes that data, and a Pele adapter
draws it. Muundo depends on neither.

## Requirements

- New project `source/timewarp-muundo`, package and assembly `TimeWarp.Muundo`, tests in
  `tests/timewarp-muundo-tests` (Jaribu), both in `timewarp-muundo.slnx`. No reference to
  Ramani, Pele, or Roslyn.
- `ObservedGraph`: immutable. Nodes have a name, a kind (`Project`, `Package` for a NuGet
  id, `Namespace` reserved for task 002), and an optional parent for nesting (a solution
  folder). Edges have from, to, a kind (`ProjectReference`, `PackageReference`), and
  evidence: the file and line that causes the edge.
- `ObservedGraph.Edges` can be projected to (from, to) name pairs, the input shape of
  `PackageConformance.Check` in timewarp-ramani 038.
- `SolutionReader.Read(path)`: takes a `.slnx` or a directory. Reads each project's
  `ProjectReference` and `PackageReference` items, and solution folders as parents.
  Decide between parsing the XML and evaluating with MSBuild, and record why in Notes.
  Plain XML misses references added in `Directory.Build.props`, conditions, and central
  package versions; MSBuild evaluation needs an SDK on the machine.
- A project the solution names but that is missing on disk is reported in the result, not
  thrown.
- Output is ordered the same on every run (ordinal by name), so a rendered diagram and a
  test fixture do not churn.
- Tests read small fixture solutions committed under the test project: one clean, one with
  a missing project, one with a reference declared in `Directory.Build.props`.
- Reading this repo's own solution works and is one of the tests.
- Readme says what Muundo is, what it does not do (no rules, no drawing), and shows the
  call. `./bin/dev build`, `./bin/dev test`, `ganda repo audit` pass. tw-csharp
  conventions. Files under 500 lines.

## Checklist

- [ ] Project and test project in the solution
- [ ] `ObservedGraph` with nodes, edges, evidence
- [ ] `SolutionReader`, with the XML-or-MSBuild decision recorded
- [ ] Fixture solutions and tests
- [ ] Readme
- [ ] PR open, CI green

## Session

- Created: 42c7c3e9-51a4-407c-89bb-8addc120b167 (2026-11-28), filed from a timewarp-pele session

## Notes

- Why: Steve 2026-11-28, a library separate from Ramani and from timewarp-architecture, so
  Ramani, Pele, and ganda can each use it without taking the others.
- Downstream: tasks 002, 003, 004 here; timewarp-ramani 038 takes the edge pairs.
- No release in this task. The package only has to pack.
