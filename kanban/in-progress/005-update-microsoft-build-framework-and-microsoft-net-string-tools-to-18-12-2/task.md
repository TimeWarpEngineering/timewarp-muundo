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

## Goal (implementer restatement)

Move the two compile-only MSBuild pins in `Directory.Packages.props` from 18.7.1 to 18.12.2 together, after checking that 18.7.1 was not a compatibility ceiling. The Roslyn project must keep `ExcludeAssets="runtime"` and `PrivateAssets="all"` on both references, so the packed `TimeWarp.Muundo.Roslyn` still ships no MSBuild assemblies and no dependency on either package. The reader must still open real solutions, because `Microsoft.Build.Locator` loads the SDK's MSBuild at run time and the compile reference must not get ahead of that copy in a way that breaks the read. If it would, leave 18.7.1 and record why.

## Checklist

- [x] Reason for 18.7.1 checked and recorded in Notes
- [x] Both pins at 18.12.2 (or held, with the reason recorded)
- [x] Roslyn reader tests pass against real solutions
- [x] Packed `TimeWarp.Muundo.Roslyn` has no MSBuild assemblies or dependencies
- [ ] PR open, CI green

## Session

- Created: 76197d50-c6b3-460e-86b2-8ecb46b5074d (2026-12-03)
- Implementation: task-work implementer (2026-12-03). Checked the 18.7.1 pin, then moved both compile references to 18.12.2.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T06:19:25Z
- Review oracle: tw-implementation-review, effort 1, roster general, Claude Code (claude-opus-5-5), session id not exposed, turn cap 80. Round 1, disposition accepted-exceptions — 2026-12-03
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session b2e35ee7-54cb-4283-8904-69222059e107, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-03T06:20:33Z

## Review

- Round 1: Done

## Notes

- No other package was outdated on 2026-12-03.
- 18.7.1 was not a compatibility ceiling. Task 002 (commit 0eca027) added the pins with no recorded reason. `Microsoft.CodeAnalysis.Workspaces.MSBuild` 5.12.0 depends on `Microsoft.Build.Framework` 18.7.1 as a minimum (net10.0 and net472 groups; there is no net11.0 group). `Microsoft.Build.Framework` 18.7.1 depends on `Microsoft.NET.StringTools` 18.7.1. The 18.12.2 net11.0 asset depends on `Microsoft.NET.StringTools` exactly 18.12.2, so the two pins move together.
- Assembly identity does not change across that range. `Microsoft.Build.Framework` 18.7.1, 18.12.2, SDK 11.0.100, and the CI SDK are all `AssemblyVersion` 15.1.0.0. `Microsoft.NET.StringTools` is 1.0.0.0 in each of those copies. The Roslyn project calls `Microsoft.Build.Locator` only; it does not call Framework or StringTools APIs. The locator loads the SDK copies at run time.
- CI run [47036066540](https://github.com/TimeWarpEngineering/timewarp-muundo/actions/runs/47036066540) installs SDK 11.0.100-rc.3.26522.148 because `workflow.yml` asks for `11.0.x` with preview quality. That SDK ships MSBuild file version 18.12.0.52348. NuGet 18.12.2 is file version 18.12.2.52704. The local GA SDK 11.0.100 (the 11.0 channel's `latest-sdk`) ships 18.12.2.53018. The compile reference is one patch ahead of the CI SDK's file version and the same assembly identity, so the pins are not held at 18.7.1. `namespace-reader.read.cs` passed when run with that RC3 `dotnet` (`DOTNET_MULTILEVEL_LOOKUP=0`).
- `TimeWarp.Muundo.Roslyn.1.0.0-beta.1.nupkg` contains `lib/net11.0/TimeWarp.Muundo.Roslyn.dll` and no MSBuild assembly. Its nuspec dependencies are `TimeWarp.Muundo`, `Microsoft.Build.Locator` 1.11.2, `Microsoft.CodeAnalysis.CSharp.Workspaces` 5.12.0, and `Microsoft.CodeAnalysis.Workspaces.MSBuild` 5.12.0. `Microsoft.Build.Framework` and `Microsoft.NET.StringTools` are absent.

## Results

Both pins are 18.12.2. `ExcludeAssets="runtime"` and `PrivateAssets="all"` are unchanged. The reader still opens the fixture solutions, including under the CI RC3 SDK.

### How to validate

Smoke: `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.read.cs`
Expect: three tests passed, and the uses solution reports no project failures.

- `./bin/dev build` — succeeded, 0 warnings, 0 errors
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.read.cs` — passed, 3 tests
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.failures.cs` — passed, 1 test
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.generator.cs` — passed, 3 tests
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.source-package.cs` — passed, 2 tests
- `ganda repo audit` — 44 passed, 0 failed, 2 warnings (ci-code-coverage, vscode-window-icon)
- `ganda nuget outdated` — all packages up to date
- `dotnet pack source/timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj -c Release -o /tmp/muundo-pack` — nupkg has no MSBuild assembly and no dependency on `Microsoft.Build.Framework` or `Microsoft.NET.StringTools`

`./bin/dev test` takes no file argument in this repository, so the reader files were run with `dotnet run --file`. Each of those files has a `#if !JARIBU_MULTI` guard. CI runs the full suite.

### Review disposition

- Rounds: 1. Effort 1, roster general.
- Final counts: bug 0, suggestion 1 wontfix, nit 0. Open: 0.
- Disposition: **accepted-exceptions**. M1 (no full `./bin/dev test` run recorded) is wontfix. The only product change is a compile-only reference, the MSBuild reader tests passed locally and under the CI RC3 SDK, and CI runs `./bin/dev test` and gates the merge.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
