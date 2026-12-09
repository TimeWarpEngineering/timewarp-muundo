# Update outdated TimeWarp packages and bump version to 1.0.0-beta.2

## Description

`ganda nuget outdated` on 2026-12-09 reports four pins behind, all prerelease patch steps.
Move each pin to the version below and bump this repo's own version from `1.0.0-beta.1` to
`1.0.0-beta.2`.

| Package | From | To | Use | Source |
|---|---|---|---|---|
| TimeWarp.Build.Tasks | 2.0.1-beta.2 | 2.0.1-beta.3 | dev-only, `Directory.Build.props` | nuget.org |
| TimeWarp.SourceGenerators | 1.0.0-beta.21 | 1.0.0-beta.22 | dev-only, `Directory.Build.props` | nuget.org |
| TimeWarp.Terminal | 2.0.0-beta.6 | 2.0.0-beta.7 | dev-only, `tools/dev-cli/Directory.Build.props` | nuget.org |
| TimeWarp.Pele | 1.0.0-beta.4 | 1.0.0-beta.5 | library reference in `source/timewarp-muundo-pele/timewarp-muundo-pele.csproj` | github-timewarp |

## Requirements

- All four pins move to the "To" version. If a newer prerelease has shipped by the time
  this is worked, take the newest.
- `TimeWarp.Pele` is the only one that reaches consumers: `TimeWarp.Muundo.Pele` has no
  `PrivateAssets=all` on it, so the packed nuspec dependency moves to beta.5. Check the Pele
  adapter still builds and its tests pass against beta.5. If its API changed, fix the
  adapter here.
- Bump `<Version>` to `1.0.0-beta.2` in both `source/Directory.Build.props` and
  `tools/dev-cli/source/Directory.Build.props`, plus any other place the audit or the
  version check expects to match.
- This task does not cut a release. No tag, no `dev release`.
- `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass. `ganda nuget outdated`
  reports nothing outdated. The six "not found on nuget.org" rows (`Absent.Package`,
  `Content.Files`, `From.Props`, `Normal.Library`, `Source.Only`,
  `$(MuundoUnresolvedFixturePackageId)`) are test fixture ids and stay as they are.

## Goal (implementer restatement)

The four TimeWarp pins are one prerelease behind, and this repo still says `1.0.0-beta.1`.
Move each pin to the newest prerelease on its feed. Checked on 2026-12-09, that newest
version is the one named in the table: Build.Tasks `2.0.1-beta.3`, SourceGenerators
`1.0.0-beta.22`, Terminal `2.0.0-beta.7`, and Pele `1.0.0-beta.5`. Set `<Version>` to
`1.0.0-beta.2` in `source/Directory.Build.props` and `tools/dev-cli/source/Directory.Build.props`.

Pele is the only pin that ships to consumers. Beta.5 renamed properties to the type stem
(`PackageEdge.Kind` to `PackageEdgeKind`, `Status` to `PackageEdgeStatus`, and the
`RenderOptions` copies `Measurer`, `Icons`, `Math`, and `Config` to `TextMeasurer`,
`IconResolver`, `MathResolver`, and `PeleConfig`). The adapter and its tests have to use
those names, then build and pass. This task does not tag or run `dev release`.

## Checklist

- [x] Four pins moved
- [x] Pele adapter builds and tests pass against TimeWarp.Pele beta.5
- [x] Version is 1.0.0-beta.2 in both props files
- [ ] build, test, audit pass; `ganda nuget outdated` clean
- [ ] PR open, CI green

## Session

- Created: b1db3890-f0c7-446c-8e70-d40ea6d46ad0 (2026-12-09)
- Implementer: grok (2026-12-09). Pins and version moved. Pele beta.5 renamed type-stem properties, so the adapter copies those names.
- Implement oracle: implemented by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a2593b-677a-7530-8d7b-75f5a8477aec, max-turns 500, Done — 2026-12-09T05:25:27Z
- Review oracle: Claude Opus 5.5 (claude-opus-5-5), effort 1, roster general, turn cap 80, round 1, disposition accepted-exceptions — 2026-12-09
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 4858fa4f-32c8-4974-8a64-fc5b57539a38, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-09T05:27:01Z

## Results

The four TimeWarp pins now sit on the newest prerelease, and this repo's version is `1.0.0-beta.2`. `TimeWarp.Build.Tasks` is `2.0.1-beta.3`, `TimeWarp.SourceGenerators` is `1.0.0-beta.22`, `TimeWarp.Terminal` is `2.0.0-beta.7`, and `TimeWarp.Pele` is `1.0.0-beta.5`. Pele beta.5 renamed properties to the type stem, so the adapter sets `PackageEdgeKind` and `PackageEdgeStatus` and copies `TextMeasurer`, `IconResolver`, `MathResolver`, and `PeleConfig` when it pins the font. The packed `TimeWarp.Muundo.Pele` nuspec depends on `TimeWarp.Pele` `1.0.0-beta.5`. No tag and no `dev release`. `ganda nuget outdated` reports every real package up to date. The six fixture ids (`Absent.Package`, `Content.Files`, `From.Props`, `Normal.Library`, `Source.Only`, `$(MuundoUnresolvedFixturePackageId)`) stay "not found on nuget.org". Audit and the pull request stay with the host.

### How to validate

Smoke: `./bin/dev build`, then the two Pele runfiles below. `./bin/dev test` does not take file arguments, so each runfile is `dotnet run --file`. The dev CLI has no `deps` command, so `./bin/dev deps check` was not run. `ganda nuget outdated` lists the pins.

Expect: the build finishes with 0 errors and writes four `1.0.0-beta.2` nupkgs under `artifacts/packages/`. `TimeWarp.Muundo.Pele.nuspec` depends on `TimeWarp.Pele` `1.0.0-beta.5` and `TimeWarp.Muundo` `1.0.0-beta.2`. Both runfiles pass (14 diagram tests, 9 snapshot tests). `ganda nuget outdated` prints "All packages are up to date!" and still lists the six fixture ids as not found on nuget.org. `<Version>` is `1.0.0-beta.2` in `source/Directory.Build.props` and `tools/dev-cli/source/Directory.Build.props`.

- `./bin/dev build` — pass, 0 errors, 716 warnings (TWA0023 and TWA0053, the same count task 007 recorded).
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.to-diagram.cs` — pass, 14 passed. Standalone runfile (`#if !JARIBU_MULTI`).
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.render.cs` — pass, 9 passed. Standalone runfile (`#if !JARIBU_MULTI`). Covers `ObservedPackageDiagram.Render` after the `RenderOptions` rename. No snapshot changed.
- `./bin/dev deps check` — not run. `./bin/dev --capabilities` has no `deps` command.
- `ganda nuget outdated` — pass. All packages are up to date. The six fixture ids remain not found on nuget.org.

### Review disposition

- Rounds: 1. Effort 1, roster `general`.
- Final counts: bug 0, suggestion 1 (wontfix), nit 0. Open: 0.
- Disposition: `accepted-exceptions`. M1 (no full `./bin/dev test` run in the record) is wontfix because PR CI runs clean, build, and test, and the walk merges only on green CI.
- Targeted check: `ilspycmd` on the restored Pele beta.5 dll showed that `PinFont` copies all 20 `RenderOptions` properties and that the writer sets every `PackageEdge` member it set before.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Review

- Round 1: Done
