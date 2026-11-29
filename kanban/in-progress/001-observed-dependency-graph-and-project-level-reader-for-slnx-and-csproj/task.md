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
  folder). Edges have from, to, a kind (`ProjectReference`, `PackageReference`, `SourcePackage`), and
  evidence: the file and line that causes the edge.
- `ObservedGraph.Edges` can be projected to (from, to) name pairs, the input shape of
  `PackageConformance.Check` in timewarp-ramani 038.
- `SolutionReader.Read(path)`: takes a `.slnx` or a directory. Reads each project's
  `ProjectReference` and `PackageReference` items, and solution folders as parents.
  Decide between parsing the XML and evaluating with MSBuild, and record why in Notes.
  Plain XML misses references added in `Directory.Build.props`, conditions, and central
  package versions; MSBuild evaluation needs an SDK on the machine.
- A source-only package is told apart from a normal one and gets a `SourcePackage` edge.
  Its files compile into the consumer and it adds no assembly reference, so a rule or a
  picture must not treat it as an ordinary reference. A csproj does not say which kind a
  package is. Read `obj/project.assets.json` (a package with compile-time content files
  and no `lib` assembly), and record in Notes what marks one. When the assets file is
  absent because the project was never restored, the edge stays `PackageReference` and the
  result says the kind is unknown.
- A project the solution names but that is missing on disk is reported in the result, not
  thrown.
- Output is ordered the same on every run (ordinal by name), so a rendered diagram and a
  test fixture do not churn.
- Tests read small fixture solutions committed under the test project: one clean, one with
  a missing project, one with a reference declared in `Directory.Build.props`, and one with
  a source-only package next to a normal one (a committed `project.assets.json` is enough).
- Reading this repo's own solution works and is one of the tests.
- Readme says what Muundo is, what it does not do (no rules, no drawing), and shows the
  call. `./bin/dev build`, `./bin/dev test`, `ganda repo audit` pass. tw-csharp
  conventions. Files under 500 lines.

## Goal (implementer restatement)

Ship TimeWarp.Muundo, a library that reads a `.slnx` file, or a directory that holds one, and
returns an immutable graph of the projects and packages that solution declares. A node is a
project or a NuGet package id. `Namespace` stays on the kind enum for the later namespace
reader, and this reader does not emit it. A project node can name the solution folder it sits
in. An edge is a project reference, an ordinary package reference, or a source-only package,
and it records the file and line that declare it. The library does not judge a dependency and
does not draw one, and it does not reference Ramani, Pele, or Roslyn.

Acceptance:

- The library project and the Jaribu test project are both in `timewarp-muundo.slnx`.
- A project the solution names that is missing on disk is listed on the result and does not
  throw.
- A project path listed twice is read once. Two different paths that share a project file
  name fail the read with one message that names both paths.
- A reference declared only in `Directory.Build.props` is still an edge. When the same
  reference is declared more than once, the evidence that sorts first by file path, then by
  line, is the one kept.
- A source-only package (compile-time source under `content/` or `contentFiles/`, and no
  `lib` assembly in `obj/project.assets.json`) is a `SourcePackage` edge. A normal package
  beside it stays `PackageReference`. When the assets file is absent, unreadable, or has no
  entry for the package, the edge stays `PackageReference` and the result says why the kind
  is unknown.
- `NamePairs` projects every edge, including `SourcePackage`, to (from, to) pairs in ordinal
  order. A caller that must leave source packages out filters `Edges` by kind first.
- Nodes and edges come back in ordinal name order on every read.
- An Include whose node name contains `$(`, after the reader substitutes
  `$(MSBuildThisFileDirectory)` and `$(MSBuildProjectDirectory)`, stays off the graph.
  `UnresolvedReferences` lists that include with the file and line that declare it. A project
  path such as `$(SourceDirectory)x/x.csproj` stays, because the node name is the file name.
  The reader does not evaluate `PropertyGroup`s.
- Fixtures cover a clean solution, a missing project, a props-only reference, a source-only
  package beside a normal one, an unknown package kind, a reference declared twice, and an
  include whose name is a property. Reading this repository is a test.
- The readme says what Muundo is, that it does not judge or draw, shows the call, and says
  that `NamePairs` includes every edge kind.

## Checklist

- [x] Project and test project in the solution
- [x] `ObservedGraph` with nodes, edges, evidence
- [x] `SolutionReader`, with the XML-or-MSBuild decision recorded
- [x] Source-only package detection
- [x] Fixture solutions and tests
- [x] Readme
- [ ] PR open, CI green

## Session

- Created: 42c7c3e9-51a4-407c-89bb-8addc120b167 (2026-11-28), filed from a timewarp-pele session
- Implementer: the test project carries no `NoWarn`. The build is clean without it.
- Implementer: `Directory.Packages.props` has versions for the fixture package ids
  (`From.Props`, `Normal.Library`, `Source.Only`, `Content.Files`, `Absent.Package`).
  `cpm-consistency` discovers every `PackageReference` in the repo, including fixture
  projects and props, and it reads only the root `Directory.Packages.props`. A
  fixture-local packages file would not satisfy that check. The solution does not
  restore those ids.
- Implementer: added `assets/logo.png`. `source/Directory.Build.props` already named that
  icon and the file was missing.
- Implementer: `ganda repo audit` passes with two warnings that were already the repo's.
  `ci-code-coverage` wants coverage flags on the dev test command, and the check could not
  edit that invocation. `vscode-window-icon` wants a `.vscode/settings.json`, which
  `.gitignore` keeps untracked.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-28T22:55:36Z
- Review oracle round 1 (2026-11-29): Claude Code (claude-opus-5-5), effort 3, roster general, session id not exposed. 7 open findings (M1–M7). Fix pass requested. See `review/round-1/merged.md`.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 4034a345-7fc9-42e6-8e8f-d9a2446b685c, max-turns 200, artifacts general.md, merged.md — 2026-11-28T22:59:29Z
- Review oracle round 2 (2026-11-29): Claude Code (claude-opus-5-5), effort 2, roster general, session id not exposed. M1–M7 fixed; M8 nit wontfix; disposition accepted-exceptions. See `review/round-2/merged.md` and `review/disposition.md`.
- Fix pass: `assets/logo.png` is the org logo the sibling repos pack (4778 bytes).
- Fix pass: `global.json` selects the Microsoft.Testing.Platform runner. `./bin/dev test`
  is `dotnet test`, and the .NET 10+ SDK refuses the VSTest target for this project
  without that runner.
- Fix pass: the runfile `#:project` path uses `$(SourceDirectory)`. The
  `runfile-project-directives` audit rejects a relative path.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-28T23:24:53Z
- Review oracle round 3 (2026-11-29): Claude Code (claude-opus-5-5), effort 3, roster general, session id not exposed, max-turns 200. Whole branch re-read. One new open suggestion, M9: an `Include` holding an MSBuild property becomes a node named `$(…)`. The round 2 disposition is reopened. Fix pass requested. See `review/round-3/merged.md`.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 6bb16048-d65d-49a8-a0a9-fc64edfe5149, max-turns 200, artifacts general.md, merged.md, disposition.md — 2026-11-28T23:28:41Z
- Fix pass (M9): a node name that contains `$(` stays off the graph. `UnresolvedReferences` lists the include with its file and line. A project path whose file name is literal stays, which is how `$(SourceDirectory)…/timewarp-muundo.csproj` remains the edge to `timewarp-muundo`. The fixture package include is the raw text `$(MuundoUnresolvedFixturePackageId)`. `cpm-consistency` matches that text, so the root `Directory.Packages.props` carries a `PackageVersion` with the same include. The property is set to `Muundo.Unresolved.Fixture` so MSBuild does not expand the include to empty. The solution does not restore it.
- Review oracle round 4 (2026-11-29): Claude Code (claude-opus-5-5), effort 2, roster general, session id not exposed, max-turns 120. Fix delta 0d59714 reviewed. M9 is verified fixed, and no new findings. Disposition accepted-exceptions, 0 open. See `review/round-4/merged.md` and `review/disposition.md`.

## Results

Adds the TimeWarp.Muundo library and its test project. `ObservedGraph` holds what was read
from a solution: project nodes, project and package reference edges, and the file and line
each edge came from. `SolutionReader.Read` builds it by parsing `.slnx`, `.csproj`, and
`Directory.Build.props` XML, without evaluating MSBuild. A package whose restored assets show
it is source-only becomes a `SourcePackage` edge. `NamePairs` gives the (from, to) pairs that
timewarp-ramani 038 takes. Also adds the fixture solutions, the readme, the org
`assets/logo.png`, and a `global.json` that selects the Microsoft.Testing.Platform runner.
An include whose node name contains `$(` is left off the graph and listed on
`UnresolvedReferences` with the declaring file and line.

### How to validate

Smoke: from the repository root, `SolutionReader.Read("tests/timewarp-muundo-tests/fixtures/clean")` returns projects `app` and `lib` under the solution folder `source`, a project reference from `app` to `lib`, and a package reference to `Shouldly`. That package edge stays `PackageReference`, and `UnknownPackageKinds` says the kind is unknown because `obj/project.assets.json` is absent. `SolutionReader.Read("tests/timewarp-muundo-tests/fixtures/source-package")` reports `Source.Only` and `Content.Files` as `SourcePackage`, `Normal.Library` as `PackageReference`, and `Absent.Package` as `PackageReference` with reason `PackageAbsent` on `app` and `AssetsFileUnreadable` on `broken`. `SolutionReader.Read("tests/timewarp-muundo-tests/fixtures/unresolved")` returns projects `app` and `lib`, one project reference from `app` to `lib` whose include is `$(SourceDirectory)../lib/lib.csproj`, and two `UnresolvedReferences`: package `$(MuundoUnresolvedFixturePackageId)` in `Directory.Build.props`, and project `$(DevToolsProject)` in `app/app.csproj`. That read's `UnknownPackageKinds` is empty.

Expect: node and edge order is ordinal by name on every read. A project the solution names that is missing on disk is listed on `MissingProjects` and does not throw. A path listed twice is read once. Two different paths that share a project file name throw `InvalidOperationException`, and the message names both paths. A reference that exists only in `Directory.Build.props` is an edge whose evidence file is that props file. When the same reference is declared more than once, the evidence that sorts first by file path, then line, is the one kept. Reading this repository returns `timewarp-muundo` under `source`, `timewarp-muundo-tests` under `tests`, and a project reference between them. `NamePairs` is every edge, including `SourcePackage`, as (from, to) in that same order. A caller that must leave source packages out filters `Edges` by `Kind` first. A node name that contains `$(` is absent from nodes, edges, and `NamePairs`. The same props include imported by both projects in the unresolved fixture is one `UnresolvedReferences` entry.

Gates:

- `./bin/dev build` — passed, 0 warnings, 0 errors
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.read.cs` — passed, 13 tests. The file is a standalone runfile (`#if !JARIBU_MULTI`).
- `ganda repo audit` — passed (45 passed, 0 failed, 1 warning: `ci-code-coverage`)

### Review

- Round 1 (2026-11-29, effort 3, roster general): 2 bug, 2 suggestion, 3 nit. The fix pass addresses M1–M7.
- Round 2 (2026-11-29, effort 2, roster general): M1–M7 verified fixed against ec3db76. One new nit, M8: no test checks that resolved packages stay off `UnknownPackageKinds`. M8 is wontfix with a stated rationale.
- Round 3 (2026-11-29, effort 3, roster general): the whole branch was read again. M1–M7 stay fixed and M8 stays wontfix. One new suggestion, M9: a package or project `Include` whose node name contains `$(` was becoming a node, and a package got the wrong unknown-kind reason `PackageAbsent`. This fix pass leaves that name off the graph and lists it on `UnresolvedReferences`.
- Round 4 (2026-11-29, effort 2, roster general): fix delta 0d59714 reviewed. M9 is verified fixed: a `$(` node name is left off the graph and listed on `UnresolvedReferences`, and the `unresolved` fixture test covers it. No new findings.
- Final counts: bug 2 fixed; suggestion 3 fixed; nit 3 fixed, 1 wontfix (M8). 0 open.
- Disposition: **accepted-exceptions**. M8 (nit) is wontfix: the fixture change is stated, and the unknown entry is added only on the classify-failed branch.
- M1: `assets/logo.png` is the org logo. M2: `./bin/dev test` passed, 12 tests. M3: a repeated path is read once, and a repeated project name throws with both paths. M4: `NamePairs` and the readme say every edge kind is included. M5: the fixture package versions stay in the root `Directory.Packages.props` because `cpm-consistency` requires them. M6: `NuGet` is a term. M7: tests cover `PackageAbsent`, `AssetsFileUnreadable`, and a reference declared twice.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/round-2/general.md`, `review/round-2/merged.md`, `review/round-3/general.md`, `review/round-3/merged.md`, `review/round-4/general.md`, `review/round-4/merged.md`, `review/disposition.md`.

## Review

- Round 1 findings M1–M7 fixed on the fix pass and verified in round 2. M8 (nit) is wontfix. Disposition: accepted-exceptions, 0 open.
- Round 2: Done
- Round 3: fix pass addresses M9.
- Round 4: Done
## Notes

- Why: Steve 2026-11-28, a library separate from Ramani and from timewarp-architecture, so
  Ramani, Pele, and ganda can each use it without taking the others.
- Downstream: tasks 002, 003, 004 here; timewarp-ramani 038 takes the edge pairs.
- Merge added 2026-11-28 (Steve): a source-only package, Nuru DevCli for one, compiles its
  files into the consumer. UML package merge is the nearest relationship: the contents become
  part of the receiver. It is a loose reading where the package ships whole types and an
  exact one where it ships partial types the consumer completes.
  `SourcePackage` is what the Pele adapter (task 003) draws as `«merge»`.
- No release in this task. The package only has to pack.
- Reader (implementer): the reader parses project XML. It does not evaluate the project with
  MSBuild. Evaluation would apply conditions and central package versions, and it needs an
  SDK on the machine plus the Microsoft.Build assemblies. This package is the observed-data
  half Ramani and Pele call, and the namespace reader (task 002) is the project that takes
  the Roslyn and MSBuild workspace stack. A read here should not require that stack.
  Plain XML of the csproj alone would miss `Directory.Build.props`. The reader therefore
  also reads the nearest `Directory.Build.props` and `Directory.Build.targets` walking up
  from the project, and `Import` paths that are literal, `$(MSBuildThisFileDirectory)`,
  `$(MSBuildProjectDirectory)`, or `$([MSBuild]::GetPathOfFileAbove(...))`. Those imports
  are how this repository's own package references reach every project. An item that
  carries a `Condition` is still reported; the condition is not evaluated. A version that
  lives only in `Directory.Packages.props` is not part of the graph: the package id on
  `PackageReference` is the node name.
- Source-only marker (implementer): a package is source-only when `obj/project.assets.json`
  shows compile-time source and no lib assembly. Compile-time source is a file under
  `content/` or `contentFiles/` ending in `.cs`, `.vb`, `.fs`, `.fsx`, or `.csx`, or a
  `contentFiles` entry whose `buildAction` is `Compile`. A lib assembly is a `lib/**/*.dll`
  path in `libraries[].files` or in a target's `compile` or `runtime` group.
  TimeWarp.Nuru.DevCli matches: `content/any/**/*.cs`, a props file that compiles those
  files into the consumer, and no `lib` assembly. An analyzer dll under `analyzers/` is
  not a lib assembly and is not, by itself, a source package. When the assets file is
  missing, unreadable, or has no entry for the package, the edge stays `PackageReference`
  and `UnknownPackageKinds` carries the package.
- `global.json` selects `"runner": "Microsoft.Testing.Platform"`. `./bin/dev test` runs
  `dotnet test`, and the .NET 10+ SDK refuses the VSTest target for a testing-platform
  project unless that runner is selected.
- A project path listed twice is read once. Two different paths with the same project
  file name fail the read, and the message names both paths.
- Node names (implementer): a project node is the project file name without the extension.
  A package node is the package id as written. The parent of a project is the solution
  folder `Name` with leading and trailing slashes removed (`/source/` is `source`).
- Unresolved include (implementer): after substituting `$(MSBuildThisFileDirectory)` and
  `$(MSBuildProjectDirectory)`, a node name that contains `$(` is left off the graph.
  A package name is the Include text. A project name is the file name without the
  extension, so `$(SourceDirectory)x/x.csproj` stays a project named `x`.
  `UnresolvedReferences` lists the include, the declaring file, and the line. The same
  file and line are listed once when several projects import that file. PropertyGroups
  are not read. The package ids in timewarp-architecture are composed from other
  properties, and reading those needs MSBuild evaluation.

## Parked

2026-11-29 at merge: Repo audit has blocking failures at /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-muundo/task-001-observed-dependency-graph-and-project-level-reader; refusing merge. - kanban-landed: 1 live claim kitchen(s) differ from origin-home - KitchenNotLanded: 001: kanban/in-progress/001-observed-dependency-graph-and-project-level-reader-for-slnx-and-csproj/task.md Pass --skip-audit to override (emergency only).

No failing command output.
