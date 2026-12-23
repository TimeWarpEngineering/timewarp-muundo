# Architecture: observed and intended

Step 2 of the review. Observed edges come from manifests and runfile lines only. Intent comes from the
sources in the `tw-review-standards` Evidence policy. The proposed diagram is a later output
(`proposed-architecture.md`).

## Observed diagram (packable projects)

```mermaid
flowchart TD
  subgraph muundo["timewarp-muundo"]
    core["TimeWarp.Muundo"]
    roslyn["TimeWarp.Muundo.Roslyn"]
    conformance["TimeWarp.Muundo.Conformance"]
    pele["TimeWarp.Muundo.Pele"]
    devtools["TimeWarp.Muundo.DevTools"]
  end
  subgraph siblings["Sibling packages"]
    ramani["TimeWarp.Ramani.Packages"]
    twpele["TimeWarp.Pele"]
    diagrams["TimeWarp.DevTools.Diagrams"]
  end
  roslyn -->|E1| core
  conformance -->|E2| core
  conformance -->|E3| roslyn
  conformance -->|E4| ramani
  pele -->|E5| core
  pele -->|E6| twpele
  devtools -->|E7| core
  devtools -->|E8| pele
  devtools -->|E9| diagrams
```

| Edge | From | To | Kind | Evidence |
|------|------|----|------|----------|
| E1 | Muundo.Roslyn | Muundo | project | `source/timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj:17` |
| E2 | Muundo.Conformance | Muundo | project | `source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj:16` |
| E3 | Muundo.Conformance | Muundo.Roslyn | project | `source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj:17` |
| E4 | Muundo.Conformance | TimeWarp.Ramani.Packages | package | `source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj:18` |
| E5 | Muundo.Pele | Muundo | project | `source/timewarp-muundo-pele/timewarp-muundo-pele.csproj:19` |
| E6 | Muundo.Pele | TimeWarp.Pele | package | `source/timewarp-muundo-pele/timewarp-muundo-pele.csproj:20` |
| E7 | Muundo.DevTools | Muundo | project | `source/timewarp-muundo-dev-tools/timewarp-muundo-dev-tools.csproj:16` |
| E8 | Muundo.DevTools | Muundo.Pele | project | `source/timewarp-muundo-dev-tools/timewarp-muundo-dev-tools.csproj:17` |
| E9 | Muundo.DevTools | TimeWarp.DevTools.Diagrams | package | `source/timewarp-muundo-dev-tools/timewarp-muundo-dev-tools.csproj:18` |

`TimeWarp.Muundo` has no `ProjectReference` or `PackageReference` in
`source/timewarp-muundo/timewarp-muundo.csproj`.

## Observed edges outside the diagram

| Edge | From | To | Kind | Evidence |
|------|------|----|------|----------|
| E10 | Muundo.Roslyn | `timewarp-muundo-roslyn-tests` | InternalsVisibleTo | `source/timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj:16` |
| E11 | muundo-tests | Muundo | project, `#:project` | `tests/timewarp-muundo-tests/timewarp-muundo-tests.csproj:11`; `solution-reader.read.cs:2`; `solution-reader.list-projects.cs:2` |
| E12 | muundo-roslyn-tests | Muundo.Roslyn | project, `#:project` | `tests/timewarp-muundo-roslyn-tests/timewarp-muundo-roslyn-tests.csproj:14`; line 2 of four of its test files; line 2 of `source-package-files.try-get-id.cs`, which sets `AssemblyName` on line 3 to match E10 |
| E13 | muundo-conformance-tests | Muundo.Conformance | project, `#:project` | `tests/timewarp-muundo-conformance-tests/timewarp-muundo-conformance-tests.csproj:15`; `solution-conformance.check.cs:2` |
| E14 | muundo-conformance-tests | TimeWarp.Ramani.Packages | package | `tests/timewarp-muundo-conformance-tests/timewarp-muundo-conformance-tests.csproj:12` |
| E15 | muundo-pele-tests | Muundo, Muundo.Pele | project, `#:project` | `tests/timewarp-muundo-pele-tests/timewarp-muundo-pele-tests.csproj:11-12`; lines 2-3 of both test files |
| E16 | muundo-dev-tools-tests | Muundo.DevTools | project, `#:project` | `tests/timewarp-muundo-dev-tools-tests/timewarp-muundo-dev-tools-tests.csproj:11`; `observed-package-reader.read.cs:2` |
| E17 | every test project | TimeWarp.Jaribu | package | `tests/Directory.Build.props:14` |
| E18 | every test project | TimeWarp.Jaribu.TestingPlatform | package | line 8 (core, pele, dev-tools) or 11 (roslyn, conformance) of each test `.csproj` |
| E19 | muundo-roslyn-tests | TimeWarp.Amuru, TimeWarp.Amuru.Tools | package | `tests/timewarp-muundo-roslyn-tests/Directory.Build.props:6-7` |
| E20 | dev CLI | TimeWarp.Nuru, Nuru.DevCli, Amuru, Amuru.Tools, Terminal | package | `tools/dev-cli/Directory.Build.props:34-39` |
| E21 | every project | TimeWarp.SourceGenerators, TimeWarp.Build.Tasks | package, `PrivateAssets="all"` | `Directory.Build.props:8` |

Left off, per the edge-set rule: third-party packages whose types appear in no public signature
(`Microsoft.CodeAnalysis.*`, `Microsoft.Build.*`, `Microsoft.NET.StringTools` in Muundo.Roslyn, and
Shouldly and `BannedApiAnalyzers`). References inside `tests/**/fixtures/` are reader input, not edges.

## Structure checks from the edges alone

- **Cycles:** none. The packable order is core, then Roslyn and Pele, then Conformance and DevTools.
- **Transitive leaks:** none found in the public declarations. Each foreign type in a public
  signature comes from a package its project references, and those references carry no
  `PrivateAssets`, so they reach consumers.

| Package | Foreign types in public signatures | Reaches the consumer through |
|---------|------------------------------------|------------------------------|
| Muundo.Roslyn | `ObservedGraph`, `ProjectSet` | E1. No `Microsoft.CodeAnalysis` or `Microsoft.Build` type is in a public declaration |
| Muundo.Conformance | `MissingProject`, `UnresolvedReference`, `GraphEvidence`; `ProjectReadFailure`; `PackageModelDefinition` | E2; E3; E4 |
| Muundo.Pele | `ObservedGraph`, `ObservedNamePair`; `PackageDiagram`, `RenderResult`, `RenderOptions` | E5; E6 |
| Muundo.DevTools | `ISolutionDiagramReader`, `DiagramKind`, `ModelReading`, `SolutionFile`; `IServiceCollection` | E9; the `Microsoft.AspNetCore.App` framework reference in the TimeWarp.DevTools.Diagrams 1.0.0-beta.9 nuspec |

- **Implicit use:** Muundo.DevTools uses `TimeWarp.Pele` types in private code (`global-usings.cs:11`,
  `observed-package-reader.cs:42` and `:75`) with no direct reference. They arrive through E8 and E6.
  No public signature exposes them, so this is not a leak.

## Intended constraints

"Existing" means a machine check runs today. The check for R1 to R4 is
`ThisRepository_Should_MatchItsPackageModel` (`solution-conformance.check.cs:114`, model at `:360-372`),
which runs Ramani's `PackageConformance.Check` over this repository's own project and namespace edges.
A package that declares no `Depends` and has no parent may depend on nothing the model names, so
`Muundo` may not reach the other three. An edge whose other end the model does not name is reported as
unclaimed and does not fail (Ramani `package-conformance.cs:70-73`; the test asserts those are warnings).

| Rule | Statement | Intent source | Check | Observed |
|------|-----------|---------------|-------|----------|
| R1 | `TimeWarp.Muundo` must not reference `TimeWarp.Ramani.Packages` | The self-check model; Design of `solution-conformance.cs:5` ("The core packages stay free of Ramani") and `observed-name-pair.cs:5-6`; task 001 | Existing | Holds |
| R2 | `TimeWarp.Muundo` must not reference Muundo.Roslyn or Muundo.Conformance | The self-check model | Existing | Holds |
| R3 | `TimeWarp.Muundo.Roslyn` may reference only `TimeWarp.Muundo` among the modeled packages, so not Ramani | The self-check model; Design of `solution-conformance.cs:5` | Existing | Holds |
| R4 | `TimeWarp.Muundo.Conformance` may reference Muundo, Roslyn, and Ramani.Packages among the modeled packages | The self-check model | Existing | Holds |
| R5 | `TimeWarp.Muundo` must not reference Pele | Task 001 Description ("Muundo depends on neither"); task 003 Goal ("The core library stays free of Pele and Ramani") | Proposed: name Pele and Muundo.Pele in the model | Holds |
| R6 | `TimeWarp.Muundo.Pele` must not reference Ramani | Task 003 Description and Goal | Proposed: the same model change | Holds |
| R7 | `TimeWarp.Muundo` and `TimeWarp.Muundo.Pele` must not reference DevTools | Task 014 Checklist and Goal | Proposed: name DevTools and Muundo.DevTools in the model | Holds |
| R8 | `TimeWarp.Muundo.Pele` stays trim and AOT compatible | `timewarp-muundo-pele.csproj:13-15` | Existing: SDK trim and AOT analyzers | Not checked here (no build) |
| R9 | A direct `System.Console` or `ProcessStartInfo` use is reported | `BannedSymbols.txt:2-3` with `Directory.Build.props:5-6` | Existing: BannedApiAnalyzers | Not checked here (no build) |

No observed edge is forbidden by an intent source.

`ganda repo audit --list-checks` on 2026-12-23 lists no dependency-direction check, so the
self-check test is the only place R1 to R7 can be enforced today.

### Evidence gaps

| Gap | Question | Sources checked | Where the rule would live |
|-----|----------|-----------------|---------------------------|
| G1 | May Muundo.Roslyn or Muundo.Conformance reference DevTools or Pele? The readme says DevTools is referenced by one package only (`readme.md:76`), and a readme is not intent | The self-check model, Design regions of the five packages, task 001, 003, and 014 kitchens | The self-check model |
| G2 | Must the core package stay free of Roslyn and of every other NuGet package? The model forbids Muundo.Roslyn (R2) but names no `Microsoft.CodeAnalysis` package | The same, plus task 002, whose Results record that the core package does not reference Roslyn as an outcome | The self-check model, or a Design region on the core package |

## Documentation compared with the diagrams

- `readme.md:5`, `:50`, `:64`, and `:90` (core free of Ramani, Pele, and Roslyn; the adapter free of
  Ramani) agree with the observed edges.
- `readme.md:76` (DevTools referenced by one package) agrees with the observed edges. Its intent is G1.
- No drift in dependency statements. Version and count statements that may have drifted are leads for
  `build-release` in `inventory.md`.

Status: complete
