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

- [ ] New packable project here (for example `TimeWarp.Muundo.DevTools`) referencing
      `TimeWarp.DevTools.Diagrams` (package), `TimeWarp.Muundo`, and `TimeWarp.Muundo.Pele`; core
      Muundo stays free of DevTools and of Ramani
- [ ] The solution reader, ported from the deleted timewarp-dev-tools reader (git history of
      timewarp-dev-tools `source/timewarp-dev-tools-diagrams/reading/observed-package-reader.cs`)
- [ ] A test over a small `.slnx` fixture: entry kind, project elements, missing-project warning,
      and an unreadable solution as an error with no Svg
- [ ] Readme names the host call: `devtools.AddDiagrams()` plus this provider's extension

## Depends on

- timewarp-dev-tools 017 merged and `TimeWarp.DevTools.Diagrams` released to the TimeWarp feed
  with the provider contract (the package was not yet on nuget.org at task 017).

## Notes

- Decision record: timewarp-dev-tools `kanban/*/017-rfc-where-dev-tools-viewers-and-cross-repo-adapters-live/rfc/rfc.md`.
- The ganda DevTools host composes this provider with Diagrams (timewarp-ganda task 837).
