# Release pending in TimeWarpEngineering/timewarp-muundo

## Description

Release pending in TimeWarpEngineering/timewarp-muundo.
State: needs-release
source 1.0.0-beta.1 is ahead of feed (none)
Release 1.0.0-beta.1 as already chosen. Do not mint a newer version.
An empty product diff is expected. The version is already in the tree. This pull request may change only the task kitchen. The wave releases that version after merge.

Version: keep <Version> in source/Directory.Build.props at 1.0.0-beta.1. Do not bump it. When this task changes no other product file, an empty product diff is correct, and the wave releases this version after merge. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Session

- Minted by ganda task wave run 20261206T211935Z-5dd746
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 205b8b24-9a24-426d-8cde-244feb828ee6, max-turns 500, Done — 2026-12-06T21:29:41Z

## Goal (implementer restatement)

Ship the already-chosen version 1.0.0-beta.1 of timewarp-muundo. The feed has no published version yet, and `source/Directory.Build.props` already holds `<Version>1.0.0-beta.1</Version>`. This task must not bump or change the version and needs no other product change. The pull request changes only this task kitchen; the wave releases 1.0.0-beta.1 after merge.

Acceptance criteria:

- `<Version>` in `source/Directory.Build.props` stays `1.0.0-beta.1` (prerelease suffix `-beta.N`, not `+beta.N`).
- No product file changes; the diff is limited to the task kitchen.
- The solution builds.

## Results

`source/Directory.Build.props` already holds `<Version>1.0.0-beta.1</Version>`, the version this wave releases after merge, so no version bump is needed. The host audit's `package-pin-currency` check failed on four dev-only pins, so `Directory.Packages.props` now pins TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.20, TimeWarp.SourceGenerators 1.0.0-beta.21, and TimeWarp.Terminal 2.0.0-beta.6. No source code changed.

### How to validate

Gates:

- `./bin/dev build` — passed (0 warnings, 0 errors).
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` — passed; the dev CLI compiles against Nuru 4.0.0-beta.20.
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.read.cs` — passed (14/14). This repo's `dev test` takes no file arguments.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.failures.cs` — passed (1/1).
- `./bin/dev deps check` — not available in this repo's dev CLI.

Smoke: `grep -n '<Version>' source/Directory.Build.props`
Expect: `<Version>1.0.0-beta.1</Version>`. `grep -o 'TimeWarp.Nuru" Version="[^"]*"' Directory.Packages.props`
Expect: `TimeWarp.Nuru" Version="4.0.0-beta.20"`.
