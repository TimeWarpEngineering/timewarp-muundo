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

Ship a Roslyn reader, in its own package, that turns compiled type uses into the same
`ObservedGraph` the core package already uses for projects. The core package stays free of
Roslyn and MSBuild. A node is a namespace. An edge means a type in one namespace names a type
in another.

Acceptance:

- `NamespaceReader.Read` accepts a `.slnx`, a `.sln`, a `.csproj`, or a directory that holds
  one solution. Nodes are kind `Namespace`, nested by dotted name, and each lists every project
  that declares it. One namespace may list several projects, including when a source-only
  package compiles the same files into each consumer.
- An edge is recorded for a base type, an interface, a signature, an attribute, a generic
  argument, or a type named in a body. That includes a generic argument on the left of a
  qualified name (`List<T>.Enumerator`), a type named in an array rank size (`new T[N.Max]`,
  `stackalloc`), a function-pointer parameter, a named `new`, a static member access, `typeof`,
  a cast, `is`, `catch`, and a generic method argument. A `using` alone is not an edge. `var`
  is not an edge either: the inferred type of a local, `foreach`, `out var`, or deconstruction
  is not a name. A namespace does not point at itself.
- The kept evidence is the earliest file, line, and span, plus the two symbols. A field or
  event field is named by its first declarator. `AdditionalCount` is every later occurrence of
  that namespace pair.
- Edges stay inside namespaces the solution declares unless the caller turns that filter off.
- A file under a NuGet packages folder is marked with the package id. The folder list in
  `obj/project.assets.json` (`packageFolders`) is the first match; `.nuget/packages/<id>/<version>`
  is the fallback. An option leaves those types out.
- Generated trees stay in unless an option excludes them. That option also drops project
  documents under the project's `obj/` directory, such as the SDK's assembly attributes. A
  checked-in file outside `obj/` stays.
- A project that fails to load or compile is reported, and the read continues.
- Fixtures cover each use above, a using with no use, a cycle, one namespace in two projects,
  the solution-only filter, generated code, both package-path rules, and a load failure beside
  a project that still reads. `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass.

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
- Review oracle round 1: general reviewer (claude-opus-5-5), effort 3, session not reported (2026-12-03). 6 open (1 bug, 3 suggestion, 2 nit); fix pass requested for M1–M6.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 29700b45-8ed0-4ea3-8154-1f2d6ca21894, max-turns 200, artifacts general.md, merged.md — 2026-12-02T18:39:19Z
- Fix pass (review round 1): implementer-cursor (2026-12-03). The walker now records a generic argument on the left of a qualified name, a type named in an array rank size (including stackalloc), a function-pointer parameter, and a static member access. `var` (local, foreach, out var, deconstruction) is not an edge. A field or event field is named by its first declarator. Project documents under the project's `obj/` directory count as generated. `packageFolders` is covered by a direct test. `ganda repo audit --fix` bumped the dev-only pins Amuru 3.0.0-beta.12, Jaribu 1.0.0-beta.20, and Nuru 4.0.0-beta.19, and set the executable bit on the Roslyn runfiles.
- Review oracle round 2: general reviewer (claude-opus-5-5), effort 3, session not reported (2026-12-03). Re-verified M1–M6 as fixed against `4f3040f`; no new findings. Disposition clean.

## Results

`TimeWarp.Muundo.Roslyn` reads a `.slnx`, `.sln`, `.csproj`, or a directory with one solution and returns an `ObservedGraph` of namespace nodes and `NamespaceUse` edges. The core package still does not reference Roslyn. A namespace node lists every project that declares it and nests under its parent name. An edge is a type use: a base, an interface, a signature, an attribute, a generic argument (including one on the left of a qualified name), or a type named in a body (named `new`, static member access, `typeof`, cast, `is`, `catch`, generic method argument, array rank size, function-pointer parameter). A `using` alone is not an edge. `var` is not an edge: a local, `foreach`, `out var`, or deconstruction names no type. The kept evidence is the earliest file, line, and span; a field or event field is named by its first declarator. `AdditionalCount` is the rest. One project that fails to load or compile is reported and the rest are still read.

The solution-only filter is on by default. Source-package types are marked with the package id, from `packageFolders` in `obj/project.assets.json` or from a `.nuget/packages/<id>/<version>` path, and can be left out. Generated trees are included unless excluded. That option also drops project documents under the project's `obj/` directory. A file-based host has to set `JsonSerializerIsReflectionEnabledByDefault` and `DynamicCodeSupport`, because the workspace build host serializes with reflection.

### How to validate

Smoke: `NamespaceReader.Read` on `tests/timewarp-muundo-roslyn-tests/fixtures/uses/uses.slnx`.
Expect: no edge to `Zeta`. `Shared` lists projects `app` and `other`. `Beta` to `Alpha` evidence is `app/types.cs`, symbols `Beta.Dog` and `Alpha.Animal`, additional count 4. `Beta` to `Epsilon` names `Beta.Dog.Box`. `Beta` to `Iota` is `List<Iota.Token>.Enumerator` and names `Iota.Token`. `Beta` to `Kappa` and `Beta` to `Sigma` each have additional count 2 (the rank size is the third use). `Beta` to `Theta` has additional count 2 (three named uses; the `var` forms are not counted) and from-symbol `Beta.Dog.Supply`. `Beta` to `Xi` names `Beta.Dog.Rung`. With generated code excluded and the solution filter off, the generated fixture has no `<global>` edge to `System.Runtime.Versioning`.

- `./bin/dev build` — succeeded, 0 warnings, 0 errors (rerun after the pin bump)
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.read.cs` — 3 passed
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/source-package-files.try-get-id.cs` — 3 passed
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.source-package.cs` — 2 passed
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.generator.cs` — 3 passed
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.failures.cs` — not rerun alone; the file was not edited. `./bin/dev test` runs it
- `./bin/dev test` — timewarp-muundo-tests 13 passed, timewarp-muundo-roslyn-tests 12 passed, 25 total, 0 failed
- `ganda repo audit` — 45 passed, 0 failed, 1 warning (ci-code-coverage). The first run failed on package-pin-currency and runfile-executable; `ganda repo audit --fix` bumped the dev-only pins and set the runfile executable bit, and this is the audit of the tree after that fix

### Review

- Rounds: 2. Roster: general (claude-opus-5-5), effort 3 (by-diff, 862 lines).
- Round 1: 6 open (1 bug, 3 suggestion, 2 nit). Round 2 re-verified the fix pass `4f3040f` by
  reading: all six fixed, no new findings.
- Final counts: bug 0 open / 1 fixed / 0 wontfix; suggestion 0 / 3 / 0; nit 0 / 2 / 0.
- Disposition: **clean** (0 open, no wontfix, no escalations).
- Paths: `review/review-framework.md`, `review/round-2/merged.md`, `review/disposition.md`.

## Review

- Round 1: M1–M6 implemented in the fix pass.
- Round 2: Done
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
  is generated when its path is empty, when the path contains both `/obj/` and `/generated/`,
  when the file sits under that project's `obj/` directory (the SDK's `AssemblyInfo` and
  `AssemblyAttributes` are project documents there), or when the compilation has the tree and the
  project does not list it as a document. A checked-in `*.g.cs` outside `obj/` is an ordinary
  document and stays when generated code is excluded.
