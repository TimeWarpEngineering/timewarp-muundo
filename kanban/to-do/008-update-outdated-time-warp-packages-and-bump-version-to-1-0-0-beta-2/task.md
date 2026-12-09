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

## Checklist

- [ ] Four pins moved
- [ ] Pele adapter builds and tests pass against TimeWarp.Pele beta.5
- [ ] Version is 1.0.0-beta.2 in both props files
- [ ] build, test, audit pass; `ganda nuget outdated` clean
- [ ] PR open, CI green

## Session

- Created: b1db3890-f0c7-446c-8e70-d40ea6d46ad0 (2026-12-09)
