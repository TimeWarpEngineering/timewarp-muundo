# Update Microsoft.Build.Framework and Microsoft.NET.StringTools to 18.12.2

## Description

`ganda nuget outdated` on 2026-12-03 reports two pins behind, both minor:
`Microsoft.Build.Framework` and `Microsoft.NET.StringTools`, 18.7.1 to 18.12.2. Move both
pins in `Directory.Packages.props` to the latest stable version.

## Requirements

- Both pins move together to the same version.
- `source/timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj` references both with
  `ExcludeAssets="runtime" PrivateAssets="all"`, because `Microsoft.Build.Locator` loads the
  SDK's own MSBuild at run time. Keep those attributes. The packed `TimeWarp.Muundo.Roslyn`
  must still carry no MSBuild assemblies and no dependency on either package.
- Before bumping, find out whether 18.7.1 was chosen for a reason: what
  `Microsoft.CodeAnalysis.Workspaces.MSBuild` 5.12.0 depends on, and which MSBuild the SDK on
  the CI runner ships. Nothing in the repo records a reason (the pins came in with task 002,
  commit 0eca027). If the newer compile reference is ahead of the SDK's MSBuild and that
  breaks the reader, stop, keep 18.7.1, and record the reason here and as a comment beside
  the pins so the audit finding can be answered.
- `./bin/dev build`, `./bin/dev test`, `ganda repo audit` pass. `ganda nuget outdated`
  reports nothing outdated.

## Checklist

- [ ] Reason for 18.7.1 checked and recorded in Notes
- [ ] Both pins at 18.12.2 (or held, with the reason recorded)
- [ ] Roslyn reader tests pass against real solutions
- [ ] Packed `TimeWarp.Muundo.Roslyn` has no MSBuild assemblies or dependencies
- [ ] PR open, CI green

## Session

- Created: 76197d50-c6b3-460e-86b2-8ecb46b5074d (2026-12-03)

## Notes

- No other package was outdated on 2026-12-03.
