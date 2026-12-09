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

- [ ] Entry-point naming decision recorded in Notes
- [ ] Read from a csproj, transitively
- [ ] Read from a directory with no slnx; skip rule recorded
- [ ] Unlisted projects reported when reading a slnx; conformance warning and error option
- [ ] NamespaceReader and SolutionReader agree on the project set
- [ ] Readme: name meaning and accepted inputs
- [ ] Version is 1.0.0-beta.4
- [ ] build, test, audit pass
- [ ] PR open, CI green

## Notes

- Why: Steve 2026-12-09, "we start at .slnx and this might be a problem because a slnx
  isn't really required to build anything", and "the readme doesn't give the swahili name
  meaning."
- First real consumer is timewarp-architecture 589. It has a `.slnx`, so it does not wait
  on this task.

## Session

- Created: b1db3890-f0c7-446c-8e70-d40ea6d46ad0 (2026-12-09)
