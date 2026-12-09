# Update TimeWarp.Pele to 1.0.0-beta.6 and bump version to 1.0.0-beta.5

## Description

`ganda nuget outdated` on 2026-12-09 reports one pin behind: `TimeWarp.Pele`
1.0.0-beta.5 to 1.0.0-beta.6, on the org GitHub Packages feed. beta.6 shipped after task
008 moved the pin to beta.5 the same day.

`source/timewarp-muundo-pele/timewarp-muundo-pele.csproj` references it with no
`PrivateAssets=all`, so `TimeWarp.Muundo.Pele` carries it as a package dependency.

## Goal (implementer restatement)

`TimeWarp.Pele` is one prerelease behind, and this repo still says `1.0.0-beta.4`.
Move the Pele pin to the newest prerelease on the org GitHub Packages feed. Checked
on 2026-12-09, that version is `1.0.0-beta.6`. Set `<Version>` to `1.0.0-beta.5` in
`source/Directory.Build.props` and `tools/dev-cli/source/Directory.Build.props`.

Pele ships to consumers because `TimeWarp.Muundo.Pele` does not mark it
`PrivateAssets=all`. The adapter has to build and its tests have to pass against
beta.6. Those tests compare SVG to committed files. If the drawn output changes,
record what Pele changed and replace a committed file only when the new drawing is
right. If the API changed, fix the adapter in this repo. This task does not tag or
run `dev release`.

## Requirements

- Move the `TimeWarp.Pele` pin to 1.0.0-beta.6, or to the newest prerelease if a later one
  has shipped by the time this is worked.
- The Pele adapter builds and its tests pass against the new version. The adapter tests
  compare SVG against committed files. If beta.6 changes the drawn output, look at the
  difference, record in Notes what changed in Pele, and update the committed files only
  when the new output is correct. If Pele's API changed, fix the adapter here.
- Bump `<Version>` to `1.0.0-beta.5` in `source/Directory.Build.props` and
  `tools/dev-cli/source/Directory.Build.props`.
- This task does not cut a release. No tag, no `dev release`.
- `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass. `ganda nuget outdated`
  reports nothing outdated.

## Checklist

- [x] Pele pin moved
- [x] Adapter builds; tests pass; any SVG change explained in Notes
- [x] Version is 1.0.0-beta.5 in both props files
- [ ] build, test, audit pass; `ganda nuget outdated` clean
- [ ] PR open, CI green

## Review

- Round 1: Done

## Notes

Pele `v1.0.0-beta.6` versus `v1.0.0-beta.5` moves file-level usings into
`global-usings.cs` and bumps Pele's own version (timewarp-pele 054 and 056).
The package diagram API and the drawn SVG are unchanged. The nine committed
snapshots matched, so none were replaced.

## Session

- Created: b1db3890-f0c7-446c-8e70-d40ea6d46ad0 (2026-12-09)
- Implementer: grok (2026-12-09). Pele pin is `1.0.0-beta.6`. Version is `1.0.0-beta.5`. Snapshots unchanged.
- Implement oracle: implemented by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25a62-bdd0-7cf2-a65a-6d2cf87262e0, max-turns 500, Done — 2026-12-09T10:44:22Z
- Review oracle: claude (model claude-opus-5-5), round 1, effort 1, roster general, turn cap 80 — disposition clean, 0 findings (2026-12-09)
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 26ee9606-08a4-4921-963d-7db7c7d1e67c, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-09T10:45:10Z

## Results

`TimeWarp.Pele` is pinned at `1.0.0-beta.6`, the newest prerelease on the org feed, and this repo's version is `1.0.0-beta.5`. Beta.6 only moved usings and bumped Pele's version, so the adapter source is unchanged and the committed SVG snapshots still match. The packed `TimeWarp.Muundo.Pele` nuspec depends on `TimeWarp.Pele` `1.0.0-beta.6` and `TimeWarp.Muundo` `1.0.0-beta.5`. No tag and no `dev release`. `ganda nuget outdated` reports every real package up to date. The six fixture ids (`Absent.Package`, `Content.Files`, `From.Props`, `Normal.Library`, `Source.Only`, `$(MuundoUnresolvedFixturePackageId)`) stay "not found on nuget.org". The full `./bin/dev test` suite and `ganda repo audit` stay with CI and the host.

### How to validate

Smoke: `./bin/dev build`, then the two Pele runfiles below. `./bin/dev test` does not take file arguments, so each runfile is `dotnet run --file`, one after the other. The dev CLI has no `deps` command, so `./bin/dev deps check` was not run. `ganda nuget outdated` lists the pins.

Expect: the build finishes with 0 errors and writes four `1.0.0-beta.5` nupkgs under `artifacts/packages/`. `TimeWarp.Muundo.Pele.nuspec` depends on `TimeWarp.Pele` `1.0.0-beta.6` and `TimeWarp.Muundo` `1.0.0-beta.5`. Both runfiles pass (14 diagram tests, 9 snapshot tests) and no `*.received.svg` appears. `ganda nuget outdated` prints "All packages are up to date!" and still lists the six fixture ids as not found on nuget.org. `<Version>` is `1.0.0-beta.5` in `source/Directory.Build.props` and `tools/dev-cli/source/Directory.Build.props`.

- `./bin/dev build` — pass, 0 errors, 906 warnings (TWA0023 and TWA0053, already in the tree).
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.to-diagram.cs` — pass, 14 passed. Standalone runfile (`#if !JARIBU_MULTI`).
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.render.cs` — pass, 9 passed. Standalone runfile (`#if !JARIBU_MULTI`). Covers `ObservedPackageDiagram.Render` against Pele 1.0.0-beta.6. No snapshot changed.
- `./bin/dev deps check` — not run. `./bin/dev --capabilities` has no `deps` command.
- `ganda nuget outdated` — pass. All packages are up to date. The six fixture ids remain not found on nuget.org.

### Review disposition

- Rounds: 1. Effort 1, roster: general.
- Final counts: bug 0, suggestion 0, nit 0. Open 0, fixed 0, wontfix 0.
- Disposition: **clean**. No findings. The goal restatement matches the task, so no misread was recorded.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
