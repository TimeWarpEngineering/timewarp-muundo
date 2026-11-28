# Round 3 — general
**Date:** 2026-11-29
**Scope reviewed:** the whole branch, `git diff master...HEAD` (66 files, 2348 lines). No product file changed after ec3db76; the commits since then touch only the kitchen. Every library source file, the test file, the fixtures, the readme, the glossary, `global.json`, `Directory.Packages.props`, the slnx, and the `## Results` record were read again at effort 3.

## Summary

The library does what the Goal restatement and the task ask, and round 1 M1–M7 stay fixed. The
Goal restatement matches the task; the added rule that two paths with one file name fail the
read is a decision the task leaves open, not a misread. A deeper read found one new gap. An
`Include` whose value still holds an MSBuild property after the reader's few substitutions
becomes a node named with the literal property expression. For a package, the result also
reports that package as absent from the assets file, which is not the cause. The org's
`timewarp-architecture` declares packages this way in 11 files. The rest of the reader holds up
against real org files: a real `TimeWarp.Nuru.DevCli` entry in a restored assets file matches
the source-only rule.

## Issues

### Issue 1 — Severity: suggestion
- File: source/timewarp-muundo/solution-reader.cs:80
- Description: `ProjectFileReader.ReplaceProperties` expands only `$(MSBuildThisFileDirectory)` and `$(MSBuildProjectDirectory)`. Any other property in an `Include` is left as text. `ReadProject` then uses that text as the node name: `to = reference.Include.Trim()` for a package, and `ProjectName(reference.Include)` for a project. `timewarp-architecture/master/Directory.Build.props:143` declares `<PackageReference Include="$(TwArchitectureAnalyzersPackageId)" />`, and 10 csproj files in that repo use `$(TwArchitectureGeneratorsPackageId)` or `$(TwArchitectureAttributesPackageId)`. Reading that solution gives a `Package` node named `$(TwArchitectureAnalyzersPackageId)` on every project. A package name that is never a real id reaches `NamePairs` and Ramani. `PackageAssetIndex.TryClassify` finds no entry with that key, so `UnknownPackageKinds` gives reason `PackageAbsent` ("The package is absent from obj/project.assets.json"), although the assets file does list the resolved package. The same happens for a project: `timewarp-state/master/source/timewarp-state-devtools-app/timewarp-state-devtools-app.csproj:23` has `<ProjectReference Include="$(DevToolsProject)">`, which becomes a `Project` node named `$(DevToolsProject)`. An include such as `$(SourceDirectory)x/x.csproj` is fine, because only the file name is used. The Notes record what the XML approach misses (conditions, versions in `Directory.Packages.props`) but not this case. No fixture or test covers it.
- Suggestion: Do not put a name that still contains `$(` on the graph. Report it on the result with the declaring file and line. One way is a new `SolutionReadResult` list of unresolved references. Another is to leave the edge out and add an `UnknownPackageKind` reason constant that says the include uses a property the reader does not evaluate. Add a fixture with one package include and one project include that use a property, assert what the result reports, and record the rule in the Notes, the `project-file-reader.cs` Design region, and the readme. Resolving properties from `PropertyGroup`s is not needed. The `timewarp-architecture` ids are built from other properties (`$(_TwPlatformVendor).Architecture.Analyzers` in `msbuild/timewarp-platform-packages.props:14`), and that is MSBuild evaluation.
- Status: open

## Re-verification of earlier findings

- M1–M7: still fixed. No product file changed after ec3db76.
- M8 (nit, wontfix in round 2): the rationale still holds. Carried as wontfix.

## Checked and fine

- Source-only rule against a real restore: `timewarp-state/master/tests/timewarp-state-tests/obj/project.assets.json` lists `TimeWarp.Nuru.DevCli/4.0.0-beta.12` with `content/any/**/*.cs`, `build/`, no `.dll`, and a target entry that has only `build/_._`. `ReadPackages` marks it Content and not Lib, so it is a `SourcePackage` edge.
- `Directory.Build.props` chain: `tests/Directory.Build.props` imports the root one through `GetPathOfFileAbove('Directory.Build.props', '$(MSBuildThisFileDirectory)../')`. `ReplaceProperties` runs before `ReplaceFunctions`, so the start argument is an absolute path. `ThisRepository_Should_Read` asserts the root props as evidence for `TimeWarp.SourceGenerators`.
- `PackageReference Update=` and `Remove=` items have no `Include` and are skipped, which is correct.
- `Sdk="…"` imports and wildcard imports do not exist on disk and are skipped.
- No org `.props`, `.targets`, or `.csproj` uses `GlobalPackageReference` or a `;`-separated reference `Include`, so the reader missing those does not affect the org today.
- Ordering, de-duplication, and the evidence tie-break match the Design regions. Each fixture's `Directory.Build.props` and `.targets` stop the walk up to the repo's root props.
- Files are under 500 lines. No reference to Ramani, Pele, or Roslyn.
