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

## Goal (implementer restatement)

Ship `TimeWarp.Muundo.Roslyn`, a second package that reads namespace-to-namespace uses from
compiled symbols. The core `TimeWarp.Muundo` package stays free of Roslyn and MSBuild. The
reader returns the same `ObservedGraph` task 001 defined: namespace nodes, nested by dotted
name, and edges where a type in one namespace uses a type in another.

Acceptance:

- `source/timewarp-muundo-roslyn` and `tests/timewarp-muundo-roslyn-tests` are in the solution.
- `NamespaceReader.Read` takes a `.slnx`, a `.sln`, a `.csproj`, or a directory that holds one
  solution. Nodes are kind `Namespace`. `Parent` is the parent namespace. Each node lists the
  project file names that declare it. One namespace may list several projects.
- An edge exists for a base type, an interface, a member signature, an attribute, a generic
  argument, or a type named in a method body. A `using` or `using static` alone is not an edge.
  A namespace does not get an edge to itself.
- Each edge keeps the earliest occurrence (file, then line, then span) and the two symbols.
  `AdditionalCount` is the number of further occurrences of that namespace pair.
- By default, edges stay inside namespaces the solution declares, so `System.*` and package
  namespaces drop out. Turning that option off keeps them.
- A type whose file sits under a NuGet packages folder is marked with that package id on the
  namespace node and on the edges that use it. An option leaves those types out.
- Source-generated trees are included unless an option excludes them.
- A project that fails to load or compile is listed with its diagnostics. The read continues.
- Fixtures cover every use kind above, a using with no use, a two-namespace cycle, one
  namespace in two projects, the solution-only filter, generated code, source-package marking,
  and a load failure beside a project that still reads.

## Checklist

- [x] Project and test project
- [x] Symbol walk for each kind of use
- [x] Evidence, first occurrence plus count
- [x] Solution-only filter and generated-code option
- [x] Namespaces declared in several projects; source-only package types marked
- [x] Load-failure reporting
- [x] Fixtures and tests
- [ ] PR open, CI green

## Session

- Created: 42c7c3e9-51a4-407c-89bb-8addc120b167 (2026-11-28), filed from a timewarp-pele session
- Implemented: cursor/grok (2026-12-03), claim worktree, gates green
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-02T18:35:09Z

## Results

`TimeWarp.Muundo.Roslyn` reads a `.slnx`, `.sln`, `.csproj`, or a directory with one solution and returns an `ObservedGraph` of namespace nodes and `NamespaceUse` edges. The core package still does not reference Roslyn. A namespace node lists every project that declares it and nests under its parent name. An edge is a type use (base, interface, signature, attribute, generic argument, or a type named in a body). A `using` alone and a value that merely has a foreign type are not edges. The kept evidence is the earliest file, line, and span; `AdditionalCount` is the rest. One project that fails to load or compile is reported and the rest are still read.

The solution-only filter is on by default. Source-package types are marked with the package id and can be left out. Generated trees are included unless excluded. A file-based host has to set `JsonSerializerIsReflectionEnabledByDefault` and `DynamicCodeSupport`, because the workspace build host serializes with reflection.

### How to validate

Smoke: `NamespaceReader.Read` on `tests/timewarp-muundo-roslyn-tests/fixtures/uses/uses.slnx`.
Expect: namespace nodes `Alpha` through `Zeta` and `Shared`, edges `Beta` to `Alpha`, `Delta`, `Epsilon`, and `Gamma`, plus the `CycleA`/`CycleB` cycle. No edge to `Zeta`. `Shared` lists projects `app` and `other`. `Beta` to `Alpha` evidence is `app/types.cs`, symbols `Beta.Dog` and `Alpha.Animal`, additional count 4.

- `./bin/dev build` — succeeded, 0 warnings, 0 errors
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.read.cs` — 3 passed
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.source-package.cs` — 2 passed
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.generator.cs` — 2 passed
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.failures.cs` — 1 passed
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.read.cs` — 13 passed (core graph types this change extended)
- `ganda repo audit` — 44 passed, 0 failed, 2 warnings (ci-code-coverage, vscode-window-icon)

## Notes

- Merge added 2026-11-28 (Steve): a source-only package, Nuru DevCli for one, compiles its
  files into the consumer. UML package merge is the nearest relationship: the contents become
  part of the receiver. It is a loose reading where the package ships whole types and an
  exact one where it ships partial types the consumer completes.
- Related: timewarp-architecture analyzer TWA0009 (slice isolation) finds one fixed kind of
  cross-namespace reference. This reader reports all of them as data.
- Source-package files are recognised by path. A file is a package file when it sits under a
  `packageFolders` entry from that project's `obj/project.assets.json` and the next two segments
  are the package id and a version, or when the path contains `.nuget/packages/<id>/<version>/`
  and the version starts with a digit. The package id is that folder name (NuGet lowercases it).
  A symbol is package-only when every source location is such a path.
- Source-generated trees are told apart by path and membership, not by a `.g.cs` suffix. A tree
  is generated when its path is empty, when the path contains both `/obj/` and `/generated/`, or
  when the compilation has the tree and the project does not list it as a document. A checked-in
  `*.g.cs` next to the project is an ordinary document and stays when generated code is excluded.
