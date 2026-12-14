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
- A missing project is a warning and an unresolved reference is info. Both point at the file and
  line that declared them.
- A read or draw failure (bad XML, a duplicate project name, IO) is an error diagnostic, and the
  reading has no Svg. The reader never throws for such a failure.
- A test runfile covers the reading's kind, its project elements, the missing-project warning, and
  an unreadable solution as an error with no Svg.
- The readme names the host call: `devtools.AddDiagrams()` plus `services.AddMuundoDiagrams()`.

## Depends on

- timewarp-dev-tools 017 merged and `TimeWarp.DevTools.Diagrams` released to the TimeWarp feed
  with the provider contract (the package was not yet on nuget.org at task 017).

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
One change from the old reader: a missing project's warning and an unresolved reference's info now
point at the file and line that declared them, not the whole `.slnx` with a record dump. A read or
draw failure is an error diagnostic with no Svg and no elements, so the catalog keeps the last good
drawing and its elements. A host adds it with `devtools.AddDiagrams()` plus
`services.AddMuundoDiagrams()`, which the root readme documents.

### How to validate

Smoke: `./bin/dev build`, then `dotnet run --file tests/timewarp-muundo-dev-tools-tests/observed-package-reader.read.cs`.
Expect: build succeeds with no warning from `source/timewarp-muundo-dev-tools` or the new test, and
the runfile reports 7/7 passed: kind, clean solution elements and Svg, missing-project warning at its
`.slnx` line, unresolved references as info at their declaring lines, duplicate project name and
malformed `.slnx` as errors with no Svg, and `AddMuundoDiagrams` registering the reader once.

Gates:

- `./bin/dev build`: passed (Build succeeded; `artifacts/packages/TimeWarp.Muundo.DevTools.1.0.0-beta.7.nupkg` packed).
- `dotnet run --file tests/timewarp-muundo-dev-tools-tests/observed-package-reader.read.cs`: passed, 7/7.
- `./bin/dev deps check`: not run; the dev CLI has no `deps` command.

Note: `TimeWarp.Muundo.DevTools` is a new package id; its first nuget.org push comes with the next
`dev release`.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 3757eb44-dc89-4b96-a612-2fbb5b80eff3, max-turns 500, Blocked — 2026-12-14T10:38:45Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 5fb89e3a-7bcc-40e5-82b5-3fd411c090c6, max-turns 500, Done — 2026-12-14T11:07:11Z

## Blocked

2026-12-14: A timewarp-dev-tools release that includes PR #17 (the provider contract), published to nuget.org as TimeWarp.DevTools.Diagrams. Then run `ganda task work 014` again. https://github.com/TimeWarpEngineering/timewarp-dev-tools/pull/17

- https://github.com/TimeWarpEngineering/timewarp-dev-tools/pull/17

## Parked

2026-12-14 at implement: A timewarp-dev-tools release that includes PR #17 (the provider contract), published to nuget.org as TimeWarp.DevTools.Diagrams. Then run `ganda task work 014` again. https://github.com/TimeWarpEngineering/timewarp-dev-tools/pull/17

No failing command output.
