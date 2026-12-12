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

- [ ] Bump the 9 packages to the target versions
- [ ] `./bin/dev build` passes
- [ ] `./bin/dev test` passes
- [ ] `ganda nuget outdated` reports no outdated packages
- [ ] `ganda repo audit` passes

## Session

- Created: c590f022-6f3b-4572-ae4b-77d78cde086a (2026-12-12)
