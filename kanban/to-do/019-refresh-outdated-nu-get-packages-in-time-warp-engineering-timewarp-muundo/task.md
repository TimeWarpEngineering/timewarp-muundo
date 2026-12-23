# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-muundo

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-muundo.
Filter: (all)
Outdated:
  TimeWarp.Nuru 4.0.0-beta.27 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tests/timewarp-muundo-roslyn-tests/Directory.Build.props)
  TimeWarp.Amuru.Tools 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tests/timewarp-muundo-roslyn-tests/Directory.Build.props)
  TimeWarp.Nuru.DevCli 4.0.0-beta.27 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Jaribu 1.0.0-beta.23 -> 1.0.0-beta.25 (dev-only: tests/Directory.Build.props)
  TimeWarp.Jaribu.TestingPlatform 1.0.0-beta.23 -> 1.0.0-beta.25 (dev-only: tests/timewarp-muundo-conformance-tests/timewarp-muundo-conformance-tests.csproj)
  Microsoft.CodeAnalysis.CSharp.Workspaces 5.12.0 -> 5.13.0 (library: source/timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj has no PrivateAssets=all)
  Microsoft.CodeAnalysis.Workspaces.MSBuild 5.12.0 -> 5.13.0 (library: source/timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj has no PrivateAssets=all)
  TimeWarp.Ramani.Packages 1.0.0-beta.34 -> 1.0.0-beta.36 (library: source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj has no PrivateAssets=all; a dev-only reference does not relax this pin)
  TimeWarp.DevTools.Diagrams 1.0.0-beta.8 -> 1.0.0-beta.9 (library: source/timewarp-muundo-dev-tools/timewarp-muundo-dev-tools.csproj has no PrivateAssets=all)
Bump the dev-only pins in this same task, so one release carries them.
After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
Edit Directory.Packages.props in this repo only.
Microsoft.CodeAnalysis.CSharp ceiling Microsoft.CodeAnalysis.CSharp=sdk-roslyn (5.12.0), selected 5.12.0, deferred incompatible 5.13.0

Version: set <Version> in source/Directory.Build.props from 1.0.0-beta.11 to 1.0.0-beta.12 in this pull request. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Session

- Minted by ganda task wave run 20261223T000515Z-1aec6b
- Wave plan: release 1.0.0-beta.12
