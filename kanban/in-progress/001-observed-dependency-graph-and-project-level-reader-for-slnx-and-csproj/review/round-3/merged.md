# Round 3 — merged findings
**Date:** 2026-11-29
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 2 | 0 |
| suggestion | 1 | 2 | 0 |
| nit | 0 | 3 | 1 |

## Issues

### M9 — Severity: suggestion — Status: open
- File: source/timewarp-muundo/solution-reader.cs:80
- Description: An `Include` that still holds an MSBuild property after the reader's two substitutions (`$(MSBuildThisFileDirectory)`, `$(MSBuildProjectDirectory)`) becomes a node named with the literal expression. A package edge then also gets `UnknownPackageKind` reason `PackageAbsent`, which names the wrong cause. The org hits this: `timewarp-architecture` declares `<PackageReference Include="$(TwArchitectureAnalyzersPackageId)" />` in `Directory.Build.props:143`, plus 10 csproj files with `$(TwArchitectureGeneratorsPackageId)` or `$(TwArchitectureAttributesPackageId)`. `timewarp-state`'s `timewarp-state-devtools-app.csproj:23` has `<ProjectReference Include="$(DevToolsProject)">`. Reading those solutions puts nodes such as `$(TwArchitectureAnalyzersPackageId)` into `NamePairs`. The Notes do not list this among the XML approach's misses, and no test covers it.
- Suggestion: Keep a name that still contains `$(` off the graph and report it on the result with file and line, either as a new unresolved-reference list on `SolutionReadResult` or as a new `UnknownPackageKind` reason with the edge left out. A project include such as `$(SourceDirectory)x/x.csproj` keeps working, because only the file name is used. Add a fixture with one package include and one project include that use a property, and assert the result. Record the rule in the Notes, the `project-file-reader.cs` Design region, and the readme. Do not evaluate `PropertyGroup`s; the `timewarp-architecture` ids are composed from other properties, which needs MSBuild evaluation.
- Source: general (round 3)
- Disposition notes:

### M1–M7 — Status: fixed (carried)
- Round 1 IDs, fixed in ec3db76 and verified in round 2. No product file changed after ec3db76, so they stay fixed. See `review/round-2/merged.md`.

### M8 — Severity: nit — Status: wontfix (carried)
- File: tests/timewarp-muundo-tests/solution-reader.read.cs:106
- Description: No test checks that resolved packages stay off `UnknownPackageKinds`.
- Disposition notes: wontfix from round 2, decided by the review oracle. The rationale still holds. If the M9 fix pass touches the `source-package` assertions, adding `UnknownPackageKinds.Count.ShouldBe(…)` there is cheap.

## Duplicates / conflicts

- Single reviewer; nothing to collapse. M1–M8 keep their IDs.

## Evidence

- No screenshots were listed under `evidence/` for this task.

## Targeted commands

All read-only. None is a build, a test run, an audit, or a hook.

- `rg` over `TimeWarpEngineering/*/master` `.csproj`, `.props`, `.targets` for `PackageReference` and `ProjectReference` includes that hold `$(`: finds the M9 cases (11 package files in `timewarp-architecture`, project includes in `timewarp-state` and `timewarp-nuru` spikes).
- `rg` over the same files for `GlobalPackageReference` and `;`-separated includes: none, so no finding.
- `python3 -I` reading `timewarp-state/master/tests/timewarp-state-tests/obj/project.assets.json`: confirms a real `TimeWarp.Nuru.DevCli` entry has `content/**/*.cs` and no `lib` dll, which matches the source-only rule.
