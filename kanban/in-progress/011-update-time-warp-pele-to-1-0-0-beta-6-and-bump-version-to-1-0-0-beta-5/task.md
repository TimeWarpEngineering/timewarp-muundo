# Update TimeWarp.Pele to 1.0.0-beta.6 and bump version to 1.0.0-beta.5

## Description

`ganda nuget outdated` on 2026-12-09 reports one pin behind: `TimeWarp.Pele`
1.0.0-beta.5 to 1.0.0-beta.6, on the org GitHub Packages feed. beta.6 shipped after task
008 moved the pin to beta.5 the same day.

`source/timewarp-muundo-pele/timewarp-muundo-pele.csproj` references it with no
`PrivateAssets=all`, so `TimeWarp.Muundo.Pele` carries it as a package dependency.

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

- [ ] Pele pin moved
- [ ] Adapter builds; tests pass; any SVG change explained in Notes
- [ ] Version is 1.0.0-beta.5 in both props files
- [ ] build, test, audit pass; `ganda nuget outdated` clean
- [ ] PR open, CI green

## Session

- Created: b1db3890-f0c7-446c-8e70-d40ea6d46ad0 (2026-12-09)
