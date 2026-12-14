# Diagrams provider for the observed package diagram

## Description

timewarp-dev-tools task 017 (RFC: where DevTools viewers and cross-repo adapters live) decided
placement rule 1A and Diagrams option 2E: the DevTools platform references no domain package, and
each domain ships its own DevTools viewer or provider. `TimeWarp.DevTools.Diagrams` kept only the
generic viewport and a provider contract. Its observed package diagram reader
(`reading/observed-package-reader.cs`, 75 lines on `TimeWarp.Muundo` and `TimeWarp.Muundo.Pele`)
was deleted there.

This task ships that reader here as a Muundo provider, so a DevTools host that adds Diagrams and
this provider draws a repository's observed package diagram again.

The provider contract (timewarp-dev-tools `source/timewarp-dev-tools-diagrams`, package
`TimeWarp.DevTools.Diagrams`):

- `ISolutionDiagramReader`: `DiagramKind DiagramKind`, `IEnumerable<ModelReading> Read(SolutionFile)`.
  `SolutionFile` gives `RepositoryRoot`, `FilePath` (the root `.slnx`), `RelativePath`,
  `ProjectPaths`, and `RelativePathOf(path)`. The catalog reads it on load and again after a project,
  solution, props or targets change; the entry's source pane shows the `.slnx` text.
- `DiagramKind` is an open record `new DiagramKind(slug, title, order)`. Keep the old slug and title
  so entry ids stay stable: `observed-package`, "Observed Package Diagram", order 0 (it leads the list).
- `ModelReading(DiagramKind, Name, Line, Svg, Mermaid, Diagnostics, Elements)`. The old reader named
  the entry "Observed packages" at line 1, mapped each project name (the Muundo node id) to
  `DiagramReferences.Format(relative csproj path, 1, projectName)`, reported missing projects as
  warnings and unresolved references as info, and turned a read or draw failure into an error
  diagnostic with no Svg. Rendered with `PackageDiagramOptions { OmitPackageNodes = true }`.
- Register with `services.AddSolutionDiagramReader<TReader>()`. Expose one extension the host calls.

## Checklist

- [x] New packable project here (for example `TimeWarp.Muundo.DevTools`) referencing
      `TimeWarp.DevTools.Diagrams` (package), `TimeWarp.Muundo`, and `TimeWarp.Muundo.Pele`; core
      Muundo stays free of DevTools and of Ramani
- [x] The solution reader, ported from the deleted timewarp-dev-tools reader (git history of
      timewarp-dev-tools `source/timewarp-dev-tools-diagrams/reading/observed-package-reader.cs`)
- [x] A test over a small `.slnx` fixture: entry kind, project elements, missing-project warning,
      and an unreadable solution as an error with no Svg
- [x] Readme names the host call: `devtools.AddDiagrams()` plus this provider's extension

## Goal (implementer restatement)

Bring the observed package diagram back to DevTools Diagrams, now as a provider that Muundo ships.
A new packable project, `TimeWarp.Muundo.DevTools`, implements `ISolutionDiagramReader` from
`TimeWarp.DevTools.Diagrams` 1.0.0-beta.6 on top of `TimeWarp.Muundo` and `TimeWarp.Muundo.Pele`.
`TimeWarp.Muundo` and `TimeWarp.Muundo.Pele` gain no DevTools reference.
It exposes one host extension, `services.AddMuundoDiagrams()`, which registers the reader with
`AddSolutionDiagramReader<T>()`.

Acceptance:

- The reader's kind is `observed-package`, "Observed Package Diagram", order 0. It returns one
  reading named "Observed packages" at line 1, drawn with `OmitPackageNodes = true`.
- Elements map each project name to `DiagramReferences.Format(<repo-relative csproj>, 1, name)`.
- A missing project is a warning and an unresolved reference is info. One declared in the `.slnx`
  is at its `.slnx` line. One declared in another file is on the `.slnx` at line 0, and its message
  names the declaring file and line (the Diagrams source pane shows only the `.slnx`; review round 1 M1).
- A read or draw failure (bad XML, a duplicate project name, IO) is an error diagnostic, and the
  reading has no Svg. The reader never throws for such a failure.
- A test runfile covers the reading's kind, its project elements, the missing-project warning, and
  an unreadable solution as an error with no Svg.
- The readme names the host call: `devtools.AddDiagrams()` plus `services.AddMuundoDiagrams()`.

## Depends on

- timewarp-dev-tools 017 merged and `TimeWarp.DevTools.Diagrams` released to the TimeWarp feed
  with the provider contract (the package was not yet on nuget.org at task 017).

## Review

- Round 1: M1 fixed in implement-fix-2 (2026-12-14)
- Round 2: Done
## Notes

- Decision record: timewarp-dev-tools `kanban/*/017-rfc-where-dev-tools-viewers-and-cross-repo-adapters-live/rfc/rfc.md`.
- The ganda DevTools host composes this provider with Diagrams (timewarp-ganda task 837).

## Results

The new packable project `TimeWarp.Muundo.DevTools` (`source/timewarp-muundo-dev-tools`) is Muundo's
provider for TimeWarp DevTools Diagrams. It references `TimeWarp.DevTools.Diagrams` 1.0.0-beta.6 (the
release that carries the provider contract from timewarp-dev-tools PR #17), `TimeWarp.Muundo`, and
`TimeWarp.Muundo.Pele`. `TimeWarp.Muundo` and `TimeWarp.Muundo.Pele` gain no new reference.
`ObservedPackageReader` implements `ISolutionDiagramReader` and is a port of the reader
timewarp-dev-tools deleted at RFC 017. It keeps the kind `observed-package` / "Observed Package
Diagram" / order 0, so entry ids stay stable. It returns one reading, "Observed packages" at line 1,
drawn with `OmitPackageNodes = true`, with each project name mapped to `<repo-relative csproj>:1 — name`.
A missing project is a warning and an unresolved `$(...)` include is info. The Diagrams source pane
shows the `.slnx` and highlights a diagnostic's line in it, so a diagnostic declared in the `.slnx`
keeps its line there, and one declared in another file (a project's `ProjectReference`, an include in
`Directory.Build.props`) sits on the `.slnx` at line 0 with the declaring file and line in its
message, as the deleted reader did. A read or
draw failure is an error diagnostic with no Svg and no elements, so the catalog keeps the last good
drawing and its elements. A host adds it with `devtools.AddDiagrams()` plus
`services.AddMuundoDiagrams()`, which the root readme documents.

Review round 1 (2026-12-14), effort 2, roster general. One bug, M1: diagnostics whose declaring file
is not the `.slnx` carried that file's line, and the Diagrams source pane highlighted that line in the
`.slnx`. Fixed in the implement-fix-2 pass: `ObservedPackageReader` keeps the path and line only when
the declaring file is the `.slnx`; otherwise the diagnostic is on the `.slnx` at line 0 and its message
ends `(declared at <repo-relative file>:<line>)`. The unresolved-reference test and the readme follow
that rule. Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`.

Review round 2 (2026-12-14), effort 1, roster general. Re-checked M1 on the fix delta (`eaee51e`). `ObservedPackageReader.Diagnostic` keeps the path and line when the declaring file is the `.slnx`, and otherwise emits the diagnostic on the `.slnx` at line 0 with the declaring file and line in the message. The unresolved test, the missing-project assertions, and the readme follow that rule. No new findings. Disposition: clean. Final counts: bug 1 fixed, 0 open, 0 wontfix. Paths: `review/review-framework.md`, `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md`.

### How to validate

Smoke: `./bin/dev build`, then `dotnet run --file tests/timewarp-muundo-dev-tools-tests/observed-package-reader.read.cs`.
Expect: build succeeds with no warning from `source/timewarp-muundo-dev-tools` or the new test, and
the runfile reports 7/7 passed: kind, clean solution elements and Svg, missing-project warning at its
`.slnx` line, unresolved references from `Directory.Build.props` and `app.csproj` as info on the
`.slnx` at line 0 naming their declaring file and line, duplicate project name and
malformed `.slnx` as errors with no Svg, and `AddMuundoDiagrams` registering the reader once.

Gates:

- `./bin/dev build` (fix pass, M1): passed, Build succeeded, 0 errors, no warning from `source/timewarp-muundo-dev-tools`.
- `dotnet run --file tests/timewarp-muundo-dev-tools-tests/observed-package-reader.read.cs` (fix pass, M1): passed, 7/7.
- `./bin/dev deps check`: not run; the dev CLI has no `deps` command.

Note: `TimeWarp.Muundo.DevTools` is a new package id; its first nuget.org push comes with the next
`dev release`.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 3757eb44-dc89-4b96-a612-2fbb5b80eff3, max-turns 500, Blocked — 2026-12-14T10:38:45Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 5fb89e3a-7bcc-40e5-82b5-3fd411c090c6, max-turns 500, Done — 2026-12-14T11:07:11Z
- Review oracle: general (grok), effort 2, roster general, round 1, 2026-12-14. The harness did not expose a vendor session id.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a2743c-30fe-74c0-b609-27773c1fd032, max-turns 120, artifacts general.md, merged.md — 2026-12-14T11:16:08Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 3c2ddfdc-2d06-49dc-b05c-82603d7507ce, max-turns 500, Done — 2026-12-14T11:17:56Z
- Review oracle: general (grok), effort 1, roster general, round 2, 2026-12-14. The harness did not expose a vendor session id.

## Learnings

- Misread (review round 1): the restatement's acceptance says a missing project and an unresolved reference both point at the file and line that declared them. The task says the reader is a port of the deleted timewarp-dev-tools reader, which reported those diagnostics on the solution path at line 0. The reader implements the restatement's sentence. That is M1.
- Round 2 check: the updated restatement matches the original task and the M1 rule (an `.slnx` declaration keeps its line; a declaration in another file is on the `.slnx` at line 0 and names the declaring file and line). No new misread.

## Blocked

2026-12-14: A timewarp-dev-tools release that includes PR #17 (the provider contract), published to nuget.org as TimeWarp.DevTools.Diagrams. Then run `ganda task work 014` again. https://github.com/TimeWarpEngineering/timewarp-dev-tools/pull/17

- https://github.com/TimeWarpEngineering/timewarp-dev-tools/pull/17

## Parked

2026-12-14 at implement: A timewarp-dev-tools release that includes PR #17 (the provider contract), published to nuget.org as TimeWarp.DevTools.Diagrams. Then run `ganda task work 014` again. https://github.com/TimeWarpEngineering/timewarp-dev-tools/pull/17

No failing command output.
