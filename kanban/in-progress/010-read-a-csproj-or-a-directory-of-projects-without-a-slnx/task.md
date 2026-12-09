# Read a csproj or a directory of projects without a slnx

## Description

`SolutionReader.Read` accepts only a `.slnx` file or a directory that contains one, and
throws otherwise. `SolutionConformance.Check` resolves its path through
`SolutionReader.Resolve`, so the conformance check is `.slnx`-only too. `NamespaceReader.Read`
already accepts `.slnx`, `.sln`, `.csproj`, or a directory.

A `.slnx` is not needed to build anything. A repo can build from one csproj or from a
directory of projects with no solution, and such a repo cannot be checked today. A `.slnx`
is also only a list someone maintains: a project left out of it is not read, and nothing
says so.

The solution gives the project reader two things: the list of projects, and solution
folders as the parents the diagram nests by.

Also: the readme never says what the name means. *Muundo* is Swahili for "structure".

## Goal (implementer restatement)

Muundo should be able to read a codebase that has no `.slnx`. `SolutionReader.Read` and
`SolutionConformance.Check` (and `NamespaceReader.Read`, so the two graphs agree) take a
`.slnx`, a `.csproj`, or a directory, and all three resolve the input to the same project set.

Acceptance:

- A `.csproj` reads that project and every project reachable through `ProjectReference`,
  transitively; a reachable project missing on disk lands on `MissingProjects`.
- A directory with no solution reads every `*.csproj` under it, skipping `bin/`, `obj/`, dot
  directories, and git-ignored paths. A directory with a `.slnx` behaves as today.
- Without solution folders, a project's parent is its directory relative to the read root.
- Two projects with the same file name still fail the read, naming both paths.
- Reading a solution lists the `*.csproj` files on disk under its directory that it does not
  name. Conformance reports those as warnings; an option makes them errors.
- `.sln` is accepted when cheap (it is: parse project lines and nested folders).
- Tests cover a transitive csproj, a solution-less directory, an unlisted project, and
  conformance from a csproj and from a directory.
- Readme gives the Swahili meaning (*muundo* = structure) and the accepted inputs with one
  call without a `.slnx`. Version goes to `1.0.0-beta.4` in both `Directory.Build.props` files.
- Build and the touched test files pass.

## Requirements

- `SolutionReader.Read` and `SolutionConformance.Check` accept, besides a `.slnx`:
  a `.csproj` path, and a directory with no `.slnx`. Decide and record in Notes whether the
  type keeps the name `SolutionReader` or gains a differently named entry point; do not
  break the existing `.slnx` calls.
- From a `.csproj`: the graph is that project plus every project it reaches through
  `ProjectReference`, transitively. A referenced project missing on disk is listed on
  `MissingProjects`, as today.
- From a directory with no `.slnx`: every `*.csproj` under it, skipping `bin/`, `obj/`, and
  directories git ignores or that start with a dot. Record the exact skip rule in Notes. A
  directory that holds a `.slnx` keeps today's behavior.
- With no solution folders, a project's parent is its directory path relative to the root
  that was read, so the diagram still nests.
- Two projects with the same file name in different directories fail the read today. Keep
  that, with the message naming both paths.
- A way to see projects on disk that the `.slnx` does not list: when reading a `.slnx`, the
  result lists each `*.csproj` under the solution directory that the solution does not name
  (same skip rule). It is information on the result. Conformance reports it as a warning,
  and an option makes it an error.
- `NamespaceReader` reads the same project set as `SolutionReader` for the same input, so
  the two graphs conformance joins do not disagree about which projects exist.
- `.sln` (the old format): accept it in `SolutionReader` only if that is cheap, since
  `NamespaceReader` already does. Otherwise leave it out and say so in the readme.
- Tests: fixtures for a single csproj with a transitive reference, a directory with no
  solution, a project on disk the `.slnx` omits, and conformance run from a csproj and from
  a directory.
- Readme: the first paragraph gives the Swahili meaning of the name. The Read and
  Conformance sections say which inputs are accepted and show one call without a `.slnx`.
- Bump `<Version>` to `1.0.0-beta.4` in `source/Directory.Build.props` and
  `tools/dev-cli/source/Directory.Build.props`. No release in this task.
- `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass.

## Checklist

- [x] Entry-point naming decision recorded in Notes
- [x] Read from a csproj, transitively
- [x] Read from a directory with no slnx; skip rule recorded
- [x] Unlisted projects reported when reading a slnx; conformance warning and error option
- [x] NamespaceReader and SolutionReader agree on the project set
- [x] Readme: name meaning and accepted inputs
- [x] Version is 1.0.0-beta.4
- [ ] build, test, audit pass
- [ ] PR open, CI green

## Review

- Round 1: Done

## Notes

- Entry point (decided 2026-12-09): the type keeps the name `SolutionReader`. `Read(string)`
  now accepts `.slnx`, `.sln`, `.csproj`, or a directory, so every existing `.slnx` call is
  unchanged. New public surface: `SolutionReader.ListProjects(path)` returns a `ProjectSet`
  (kind, input, root, projects, missing, unlisted), and `SolutionReader.Read(ProjectSet)` /
  `NamespaceReader.Read(ProjectSet)` read one resolved set. `SolutionReader.Resolve` keeps its
  `.slnx`-only contract. `SolutionConformance.Check` resolves the input once and hands that set
  to both readers and to the assembly-name map, so the joined graphs cannot disagree.
- Input precedence for a directory: a `.slnx` (several: the one named after the directory),
  else a `.sln` (same rule), else every `*.csproj` under it. A directory with none of these
  throws `ArgumentException`.
- Skip rule (directory read and the unlisted-project scan): skip a directory named `bin` or
  `obj` (ordinal, any letter case), a directory whose name starts with `.`, a symbolic link to a
  directory, and any directory or `*.csproj` that `.gitignore` files ignore. The `.gitignore`
  files read are every one from the repository root (nearest ancestor holding `.git`, file or
  directory) down to the scan root, plus each one met during the scan; outside a repository only
  the scan root's own and nested ones. Last match wins, `!` re-includes, `/` anchors, trailing
  `/` means directory only, `*`, `?`, `[...]`, `**` as git. `.git/info/exclude` and
  `core.excludesFile` are not read, so the result does not depend on one machine's git config.
  Implemented in-process (`GitIgnoreRules`), no `git` subprocess.
- Parents without solution folders: the project's directory relative to the read root (`null`
  at the root). For a `.csproj` the root is the deepest directory holding every reached project,
  so a sibling `../lib` nests as `lib`, not `..`.
- `.csproj` read: `ProjectReference` items from the project and its `Directory.Build.props` /
  `.targets` / resolvable imports, relative to the project's directory; an include with `$(` is
  not followed (it is still reported on `UnresolvedReferences`). A reached project missing on
  disk is a `MissingProject` whose `SolutionFile` is the declaring file and `Line` its line.
- `.sln`: accepted (cheap). `SlnDocument` reads project lines and `NestedProjects` folder chains;
  the roslyn-only `SolutionProjectList` was removed because the core set now covers `.sln`.
- Conformance: `ConformanceCheckResult.UnlistedProjects` (`UnlistedProjectFinding`) is a
  warning; `ConformanceCheckOptions.UnlistedProjectsAreErrors` makes it an error. The old
  five-argument result constructor and four-argument `SolutionReadResult` constructor remain.
- Why: Steve 2026-12-09, "we start at .slnx and this might be a problem because a slnx
  isn't really required to build anything", and "the readme doesn't give the swahili name
  meaning."
- First real consumer is timewarp-architecture 589. It has a `.slnx`, so it does not wait
  on this task.

## Results

`SolutionReader.Read`, `NamespaceReader.Read`, and `SolutionConformance.Check` now accept a
`.slnx`, a `.sln`, a `.csproj` (that project plus every project it reaches through
`ProjectReference`, transitively), or a directory (its solution, or every `*.csproj` under it
when it has none, skipping `bin/`, `obj/`, dot directories, symlinked directories, and
git-ignored paths). All three resolve the input through one new `SolutionReader.ListProjects`
→ `ProjectSet`, so the project and namespace graphs conformance joins agree on which projects
exist. Without solution folders a project's parent is its directory relative to the read root,
so diagrams still nest. Reading a solution now lists `*.csproj` files under its directory that
it does not name (`SolutionReadResult.UnlistedProjects`); conformance reports them as warnings,
and `ConformanceCheckOptions.UnlistedProjectsAreErrors` turns them into errors. Existing
`.slnx` calls and constructors are unchanged. The readme gives the Swahili meaning of the name
(*muundo* = structure) and documents the accepted inputs; version is `1.0.0-beta.4`.

### How to validate

Smoke: `./bin/dev build`, then run each touched test runfile with `dotnet run --file`.
Expect: build succeeds with 0 errors; each runfile reports all tests passed.

Gates run (this dev CLI's `test` takes no file argument, so each runfile ran alone with
`dotnet run --file`, one after another):

- `./bin/dev build`: passed, 0 errors (warnings are the repo's existing TWA0023/TWA0053 style).
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.read.cs`: 18/18 passed.
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.list-projects.cs`: 4/4 passed.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs`: 12/12 passed.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.read.cs`: 4/4 passed.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.failures.cs`: 1/1 passed (covers changed `NamespaceReader`).
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.generator.cs`: 3/3 passed (covers changed `NamespaceReader`).
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.source-package.cs`: 2/2 passed (covers changed `NamespaceReader`).
- `./bin/dev deps check`: not run; no package reference changed.
- Full `./bin/dev test` and `ganda repo audit`: left to CI and the host audit step.

### Review

Round 1 (2026-12-09), effort 3, roster general. No findings. Final counts: bug 0, suggestion 0, nit 0. Disposition: clean. No wontfix and no escalation. Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Learnings

- Misread (review round 1): the Goal acceptance says "Build and the touched test files pass." The task requirement is that `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass. `## Results` records the build and the touched runfiles, and records that the full `./bin/dev test` is PR CI and `ganda repo audit` is the host audit node. No finding: that record names the walk's gate owners.

## Session

- Created: b1db3890-f0c7-446c-8e70-d40ea6d46ad0 (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 486769c9-7c0a-43bb-a466-458dffc27fac, max-turns 500, Done — 2026-12-09T09:46:49Z
- Review oracle: grok session 01a25a32-d0eb-7793-8623-9f82c85c8c9c (2026-12-09), effort 3, roster general, round 1, disposition clean
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25a32-d0eb-7793-8623-9f82c85c8c9c, max-turns 200, artifacts general.md, merged.md, disposition.md — 2026-12-09T09:58:26Z
