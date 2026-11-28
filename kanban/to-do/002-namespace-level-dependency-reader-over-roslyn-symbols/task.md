# Namespace-level dependency reader over Roslyn symbols

## Description

Task 001 reports which project references which. A csproj cannot say which namespace uses
which, and that is the level most layering rules are written at (a UML package is a
namespace). This task adds a reader that finds namespace-to-namespace dependencies from
compiled symbols and reports them in the same `ObservedGraph`.

## Depends on

- 001

## Requirements

- New project `source/timewarp-muundo-roslyn`, package `TimeWarp.Muundo.Roslyn`, so the
  core package stays free of Roslyn and MSBuild workspace packages. Tests in
  `tests/timewarp-muundo-roslyn-tests`.
- `NamespaceReader.Read(solutionOrProjectPath)` returns an `ObservedGraph` whose nodes are
  kind `Namespace`, nested by their dotted names, each with the projects that declare it. One namespace can
  be declared in many projects: by design, and whenever a source-only package (task 001,
  `SourcePackage`) compiles the same files into each consumer.
- An edge A to B exists when a type declared in namespace A uses a type declared in
  namespace B: base types and interfaces, member signatures, attributes, generic arguments,
  and types named in method bodies. A `using` directive alone is not an edge.
- Evidence on each edge: the file, line, and the two symbols. Keep the first occurrence per
  (from, to) pair and a count of the rest, so a large solution does not produce a huge graph.
- An option limits edges to namespaces declared in the solution (default), leaving out
  `System.*` and package namespaces.
- A type that comes from a source-only package's files is marked as such on its node and
  edges, with the package id, and an option leaves those types out. Without that, every
  consumer of the package looks like it declares the package's namespaces. Record in Notes
  how the files are recognised (their path under the NuGet packages folder).
- Generated code is included by default and can be excluded by option. Record in Notes how
  source-generated trees are told apart.
- A project that fails to load or compile is reported in the result with its diagnostics,
  and the reader continues with the rest.
- Tests use fixture projects that cover each kind of use above, a `using` with no use, a
  cycle between two namespaces, and one namespace declared in two projects.
- `./bin/dev build`, `./bin/dev test`, `ganda repo audit` pass. tw-csharp conventions.
  Files under 500 lines.

## Checklist

- [ ] Project and test project
- [ ] Symbol walk for each kind of use
- [ ] Evidence, first occurrence plus count
- [ ] Solution-only filter and generated-code option
- [ ] Namespaces declared in several projects; source-only package types marked
- [ ] Load-failure reporting
- [ ] Fixtures and tests
- [ ] PR open, CI green

## Session

- Created: 42c7c3e9-51a4-407c-89bb-8addc120b167 (2026-11-28), filed from a timewarp-pele session

## Notes

- Merge added 2026-11-28 (Steve): a source-only package, Nuru DevCli for one, compiles its
  files into the consumer. UML package merge is the nearest relationship: the contents become
  part of the receiver. It is a loose reading where the package ships whole types and an
  exact one where it ships partial types the consumer completes.
- Related: timewarp-architecture analyzer TWA0009 (slice isolation) finds one fixed kind of
  cross-namespace reference. This reader reports all of them as data.
