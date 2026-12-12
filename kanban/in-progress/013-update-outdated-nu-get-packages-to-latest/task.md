# Update outdated NuGet packages to latest

## Description

`ganda nuget outdated` on master (2026-12-12) reports 9 outdated packages. Update every one
to the latest version listed below. Steven asked for all of them, 2026-12-12.

| Package | Current | Target | Use |
|---------|---------|--------|-----|
| Microsoft.Build.Framework | 18.12.2 | 18.13.1 | dev-only, `source/timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj` |
| Microsoft.NET.StringTools | 18.12.2 | 18.13.1 | dev-only, same project |
| TimeWarp.Amuru | 3.0.0-beta.12 | 3.0.0-beta.14 | dev-only, `tests/timewarp-muundo-roslyn-tests/Directory.Build.props` |
| TimeWarp.Amuru.Tools | 3.0.0-beta.12 | 3.0.0-beta.14 | dev-only, same file |
| TimeWarp.Jaribu | 1.0.0-beta.20 | 1.0.0-beta.22 | dev-only, `tests/Directory.Build.props` |
| TimeWarp.Jaribu.TestingPlatform | 1.0.0-beta.20 | 1.0.0-beta.22 | dev-only, `tests/timewarp-muundo-conformance-tests/timewarp-muundo-conformance-tests.csproj` |
| TimeWarp.Nuru | 4.0.0-beta.21 | 4.0.0-beta.22 | dev-only, `tools/dev-cli/Directory.Build.props` |
| TimeWarp.Nuru.DevCli | 4.0.0-beta.21 | 4.0.0-beta.22 | dev-only, same file |
| TimeWarp.Ramani.Packages | 1.0.0-beta.29 | 1.0.0-beta.30 | library, `source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj` |

## Goal (implementer restatement)

Nine pins sit one step behind nuget.org. Move each of them in the single central pin (`Directory.Packages.props`) to the version in the table: Microsoft.Build.Framework and Microsoft.NET.StringTools to 18.13.1, TimeWarp.Amuru and TimeWarp.Amuru.Tools to 3.0.0-beta.14, TimeWarp.Jaribu and TimeWarp.Jaribu.TestingPlatform to 1.0.0-beta.22, TimeWarp.Nuru and TimeWarp.Nuru.DevCli to 4.0.0-beta.22, and TimeWarp.Ramani.Packages to 1.0.0-beta.30. Do not add a second pin, and leave the six fixture ids that are not on nuget.org alone.

Ramani.Packages is a library dependency of the published `TimeWarp.Muundo.Conformance` package. If the version check shows `1.0.0-beta.6` already listed on nuget.org, bump `<Version>` to `1.0.0-beta.7` in both `source/Directory.Build.props` and `tools/dev-cli/source/Directory.Build.props`. Fix any build or test break the new packages cause. This task does not tag or run `dev release`.

## Requirements

- Change the versions where they are pinned (central package versions or the files above).
  Find the pin with a search; do not add a second pin.
- `TimeWarp.Ramani.Packages` is a library reference of a published package. Bump the
  package version of the repo if the repo's version check requires it.
- The six ids `ganda nuget outdated` reports as "not found on nuget.org" (`Absent.Package`,
  `Content.Files`, `From.Props`, `Normal.Library`, `Source.Only`,
  `$(MuundoUnresolvedFixturePackageId)`) are test fixtures. Leave them alone.
- Fix any build or test break the new versions cause.

## Checklist

- [x] Bump the 9 packages to the target versions
- [x] `./bin/dev build` passes
- [ ] `./bin/dev test` passes
- [x] `ganda nuget outdated` reports no outdated packages
- [ ] `ganda repo audit` passes

## Session

- Created: c590f022-6f3b-4572-ae4b-77d78cde086a (2026-12-12)
- Implementer: grok (2026-12-12). Nine pins moved in `Directory.Packages.props`. nuget.org already lists `1.0.0-beta.6`, so `<Version>` is `1.0.0-beta.7`. Adapter source unchanged.
- Implement oracle: implemented by implementer-cursor (cursor, vendor unknown, model cursor-grok-4.6-high), session d1ad3ae6-64d5-45b1-9e0d-0d7265d01685, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-12T00:45:39Z
- Review oracle: general reviewer, effort 1, claude-opus-5-5 (Claude Code, headless). Round 1 raised 0 findings. Disposition: clean (2026-12-12).
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 38b3dfd9-76c7-4d94-876b-06839f1371d6, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-12T00:46:45Z

## Results

The nine outdated pins now sit on the versions nuget.org lists, and this repo's version is `1.0.0-beta.7` because nuget.org already lists `1.0.0-beta.6`. `Microsoft.Build.Framework` and `Microsoft.NET.StringTools` are `18.13.1`, `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` are `3.0.0-beta.14`, `TimeWarp.Jaribu` and `TimeWarp.Jaribu.TestingPlatform` are `1.0.0-beta.22`, `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` are `4.0.0-beta.22`, and `TimeWarp.Ramani.Packages` is `1.0.0-beta.30`. The packed `TimeWarp.Muundo.Conformance` nuspec depends on `TimeWarp.Ramani.Packages` `1.0.0-beta.30`. The Roslyn compile references still use `ExcludeAssets="runtime" PrivateAssets="all"`, so the packed `TimeWarp.Muundo.Roslyn` nupkg still has no dependency on Framework or StringTools. No tag and no `dev release`. `ganda nuget outdated` reports every real package up to date. The six fixture ids (`Absent.Package`, `Content.Files`, `From.Props`, `Normal.Library`, `Source.Only`, `$(MuundoUnresolvedFixturePackageId)`) stay "not found on nuget.org". The full `./bin/dev test` suite and `ganda repo audit` stay with CI and the host.

### How to validate

Smoke: `./bin/dev build`, then the two covering runfiles below. `./bin/dev test` does not take file arguments, so each runfile is `dotnet run --file`, one after the other. The dev CLI has no `deps` command, so `./bin/dev deps check` was not run. `ganda nuget outdated` lists the pins.

Expect: the build finishes with 0 errors and writes four `1.0.0-beta.7` nupkgs under `artifacts/packages/`. `TimeWarp.Muundo.Conformance.nuspec` depends on `TimeWarp.Ramani.Packages` `1.0.0-beta.30` and `TimeWarp.Muundo` `1.0.0-beta.7`. Both runfiles pass (12 conformance tests, 4 namespace-reader tests). `ganda nuget outdated` prints "All packages are up to date!" and still lists the six fixture ids as not found on nuget.org. `<Version>` is `1.0.0-beta.7` in `source/Directory.Build.props` and `tools/dev-cli/source/Directory.Build.props`.

- `./bin/dev build` — pass, 0 errors, 906 warnings (TWA0023 and TWA0053, already in the tree).
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` — pass, 12 passed. Standalone runfile (`#if !JARIBU_MULTI`). Covers `SolutionConformance.Check` against TimeWarp.Ramani.Packages 1.0.0-beta.30.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.read.cs` — pass, 4 passed. Standalone runfile (`#if !JARIBU_MULTI`). Covers `NamespaceReader.Read` against Microsoft.Build.Framework 18.13.1.
- `./bin/dev deps check` — not run. `./bin/dev --capabilities` has no `deps` command.
- `ganda nuget outdated` — pass. All packages are up to date. The six fixture ids remain not found on nuget.org.

### Review

- Rounds: 1. Roster: general (effort 1).
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Review

- Round 1: Done
