# Inventory

Step 1 of the review. Paths are relative to the source checkout in `scope.md`.

What this unit read: every manifest, props, and config file listed here except `.gitignore`, `.envrc`,
`.vscode/tasks.json`, and most of `.editorconfig`; the Purpose and Design regions and the declarations
of every `source/` file; test names; and three files in full or nearly so (`solution-reader.cs`,
`solution-conformance.cs`, `observed-package-reader.cs`). It did not review method bodies. Nothing here
counts as `examined` for `coverage.md`.

## Snapshot

- Identity: see `scope.md`. Changed paths: none, so no finding rests on an uncommitted file.
- `timewarp-muundo.slnx` lists 5 source projects and 5 test projects. All target `net11.0`.
- Package version: `1.0.0-beta.12` for all five packages (`source/Directory.Build.props:20`).

## Projects and packages

| Project | Package | Source files / lines | Owns |
|---------|---------|----------------------|------|
| `source/timewarp-muundo/` | `TimeWarp.Muundo` | 25 / 2287 | The observed graph types, input resolution (`ProjectSet`), and the project and package reader. BCL only |
| `source/timewarp-muundo-roslyn/` | `TimeWarp.Muundo.Roslyn` | 12 / 1067 | Namespace-to-namespace uses from compiled symbols through an MSBuild workspace |
| `source/timewarp-muundo-conformance/` | `TimeWarp.Muundo.Conformance` | 9 / 668 | The join: maps observed names to bound names and runs Ramani's `PackageConformance.Check` per edge |
| `source/timewarp-muundo-pele/` | `TimeWarp.Muundo.Pele` | 5 / 600 | Observed graph to Pele `PackageDiagram` and SVG. AOT compatible (`timewarp-muundo-pele.csproj:13-15`) |
| `source/timewarp-muundo-dev-tools/` | `TimeWarp.Muundo.DevTools` | 4 / 172 | The DevTools Diagrams provider over the core reader and the Pele adapter |

File and line counts include the `.csproj`. The five source projects are all packable; test projects
are not (`tests/Directory.Build.props:9`).

Non-solution code: `tools/dev-cli/dev.cs`, a runfile that compiles `tools/dev-cli/endpoints/**` and
`global-usings.cs` through `tools/dev-cli/Directory.Build.props:26-30`. 10 files, 1137 lines. No
`package.json`, `go.mod`, or other non-.NET manifest exists.

### Shared build configuration

| File | Role |
|------|------|
| `Directory.Packages.props` | Central package versions. Also pins the made-up ids the reader fixtures declare (`Absent.Package`, `Source.Only`, and so on), because the `cpm-consistency` audit check requires it |
| `Directory.Build.props` | Imports `msbuild/repository.props`; adds `BannedApiAnalyzers`, `TimeWarp.SourceGenerators`, and `TimeWarp.Build.Tasks` to every project |
| `source/Directory.Build.props` | Package metadata, version, pack on Release build into `artifacts/packages` |
| `tests/Directory.Build.props` | Shouldly, Jaribu, shared usings |
| `tools/dev-cli/Directory.Build.props` | Nuru, Amuru, Terminal, AOT, 17 suppressed rule ids |
| `tools/dev-cli/source/Directory.Build.props` | A second copy of the package metadata, version `1.0.0-beta.7` |
| `BannedSymbols.txt` | Bans `System.Console` and `ProcessStartInfo` |
| `nuget.config` | nuget.org only |
| `.tools/timewarp/` | Dev CLI config, ganda config, analyzer suppression baseline |

## Ownership inside each package

### core

| Responsibility | Types |
|----------------|-------|
| Graph data | `ObservedGraph`, `ObservedNode`, `ObservedNodeKind`, `ObservedEdge`, `ObservedEdgeKind`, `ObservedNamePair`, `GraphEvidence` |
| Input to project set | `ProjectSet`, `ProjectSetEntry`, `ProjectSetKind`, internal `ProjectSetReader`, `SlnxDocument`, `SlnDocument`, `ProjectDiscovery`, `GitIgnoreRules` |
| References of one project | `SolutionReader`, internal `ProjectFileReader`, `PackageAssetIndex` |
| What could not be read | `SolutionReadResult`, `MissingProject`, `UnknownPackageKind`, `UnresolvedReference`, `UnresolvedReferenceKind` |

### roslyn

`NamespaceReader` (entry), `NamespaceReadOptions`, `NamespaceReadResult`, `ProjectReadFailure` are
public. Internal: `MsBuildRegistration`, `NamespaceUseWalker` (syntax to uses),
`NamespaceGraphBuilder` (uses to graph), `SourcePackageFiles`, `SymbolNames`, `ProjectFailureLog`.

### conformance

`SolutionConformance.Check` (entry), `ConformanceCheckOptions`, `ConformanceCheckResult`,
`ConformanceViolation`, `UnclaimedNameFinding`, `UnlistedProjectFinding` are public. Internal:
`AssemblyNames` (project file to `AssemblyName`, its own XML read).

### pele and dev-tools

`ObservedPackageDiagram` (`ToDiagram`, `Render`) and `PackageDiagramOptions` are public;
`PackageDiagramWriter` is internal. DevTools has `ObservedPackageReader` and
`MuundoDiagramsServiceCollectionExtensions.AddMuundoDiagrams`.

## Public surface

Entry points a consumer calls:

| Call | Declared at |
|------|-------------|
| `SolutionReader.Read(string)`, `Read(ProjectSet)`, `ListProjects(string)`, `Resolve(string)` | `source/timewarp-muundo/solution-reader.cs:41`, `:53`, `:88`, `:102` |
| `NamespaceReader.Read(string, options)`, `Read(ProjectSet, options)` | `source/timewarp-muundo-roslyn/namespace-reader.cs:36`, `:49` |
| `SolutionConformance.Check(definition, path, options)` | `source/timewarp-muundo-conformance/solution-conformance.cs:49` |
| `ObservedPackageDiagram.ToDiagram`, `Render` (two overloads each) | `source/timewarp-muundo-pele/observed-package-diagram.cs:36`, `:53`, `:73`, `:92` |
| `AddMuundoDiagrams()`, `ObservedPackageReader.Read(SolutionFile)` | `source/timewarp-muundo-dev-tools/muundo-diagrams-service-collection-extensions.cs:15`, `observed-package-reader.cs:31` |

Dev CLI routes defined here: `build`, `test`, `verify-samples` (its Design region calls it a stub),
and `workflow` (`tools/dev-cli/endpoints/`). `clean`, `self-install`, `check-version`, and `release`
come from the source package `TimeWarp.Nuru.DevCli` (`tools/dev-cli/dev.cs:22-24`).

No HTTP endpoint and no consumer template exists.

Org consumers found in sibling checkouts on this machine (central pins only, call sites not read):
`timewarp-architecture` pins `Conformance` and `DevTools` 1.0.0-beta.12; `timewarp-ganda` pins
`DevTools` 1.0.0-beta.8.

## Templates, generators, analyzers, generated output

- Product code ships no template, source generator, or analyzer.
- `tests/timewarp-muundo-roslyn-tests/fixtures/generated/generator/emit-generator.cs` is a source
  generator used only as reader input.
- Analyzers and generators consumed: `TimeWarp.SourceGenerators`, `BannedApiAnalyzers`, Nuru's
  route generator (dev CLI).
- Committed generated output: nine SVG snapshots in `tests/timewarp-muundo-pele-tests/snapshots/`,
  compared by `observed-package-diagram.render.cs`.

## Tests

Every test file is both a Jaribu runfile and part of a test project.

| Test project | Test files | Test methods | Covers |
|--------------|-----------|--------------|--------|
| `timewarp-muundo-tests` | 2 | 22 | `SolutionReader.Read`, `ListProjects`, `Resolve` over fixtures, temp trees, and this repository |
| `timewarp-muundo-roslyn-tests` | 5 | 13 | Uses, failures, generated code, source packages; `SourcePackageFiles` through `InternalsVisibleTo` |
| `timewarp-muundo-conformance-tests` | 1 | 12 | `SolutionConformance.Check` over fixtures and this repository |
| `timewarp-muundo-pele-tests` | 2 | 23 | Mapping rules and SVG snapshots |
| `timewarp-muundo-dev-tools-tests` | 1 | 7 | The DevTools reader over the core fixtures, and registration |

No test project covers `tools/dev-cli/` or the workflow. `GitIgnoreRules`, `SlnDocument`,
`PackageAssetIndex`, and `AssemblyNames` have no test file of their own; they are reached through the
entry points above.

## Leads for boundary reviewers

Facts noticed while listing files. They are not findings: no ID, no verdict. The owning reviewer
checks them, and finding nothing is a valid result.

| Boundary | Fact |
|----------|------|
| `core` | `SolutionReader.Resolve` (`solution-reader.cs:102`) accepts only `.slnx`, while `Read` accepts four input kinds. Its Design region says it stays public so callers do not copy the rule; check who calls it |
| `conformance` | The model this repository checks itself against (`solution-conformance.check.cs:360-372`) binds `Muundo`, `Roslyn`, `Conformance`, and `Ramani.Packages`. It has no `Pele` or `DevTools` package, and an edge with an unclaimed end is a warning, not a violation |
| `conformance` | `AssemblyNames` reads project XML with its own condition and precedence rules, beside `ProjectFileReader` in core |
| `roslyn` | `Microsoft.Build.Framework` and `Microsoft.NET.StringTools` are compile-only references (`timewarp-muundo-roslyn.csproj:22-23`) pinned apart from the SDK that the locator loads |
| `diagrams` | `PinFont` copies every Pele `RenderOptions` property by hand (`observed-package-diagram.cs:7-9`), so a new Pele property is lost until it is added here. Pele has moved from beta.4, where task 003 checked the copy, to beta.8 |
| `build-release` | `tools/dev-cli/source/Directory.Build.props:7` says `1.0.0-beta.7` and `source/Directory.Build.props:20` says `1.0.0-beta.12`. `readme.md:112` tells a release to bump both |
| `build-release` | `workflow.yml:6` and `workflow-command.cs:18` say the build packs four libraries; the solution has five packable projects |
| `build-release` | `workflow-command.release.cs:6` names Nuru.DevCli 4.0.0-beta.22 as the pinned version; `Directory.Packages.props:9` pins 4.0.0-beta.28. The Design region gives that version's gaps as the reason the release steps are copied here |

Status: complete
