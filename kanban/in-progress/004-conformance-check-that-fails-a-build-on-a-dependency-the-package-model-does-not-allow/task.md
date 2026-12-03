# Conformance check that fails a build on a dependency the package model does not allow

## Description

Join the two halves. A Ramani package model (timewarp-ramani 038) declares which
dependencies are allowed. Muundo (tasks 001 and 002) reports which exist. This task runs
`PackageConformance.Check` over a real solution and fails when the code crosses an edge the
model does not allow, naming the file and line.

`TimeWarp.Ramani.Packages` shipped in Ramani 1.0.0-beta.27 (timewarp-ramani 038), on the
org GitHub Packages feed.

## Depends on

- 001
- 002

## Requirements

- Decide where the check lives and record it in Notes. Proposed: a package
  `TimeWarp.Muundo.Conformance` in this repo that references `TimeWarp.Muundo`,
  `TimeWarp.Muundo.Roslyn`, and `TimeWarp.Ramani.Packages`. The core packages keep no
  Ramani reference.
- Decide how a repo runs it and record it in Notes: a test helper a repo calls from its own
  test project (it already compiles the model), a dev CLI command, or a `ganda repo audit`
  check. Start with the test helper. An audit check is a later timewarp-ganda task.
- The call takes a `PackageModelDefinition` and a solution path. It maps each observed node
  to a package by bound name (assembly or namespace), runs `Check`, and returns violations
  with Muundo's evidence attached.
- A failure message lists each violation as: from package, to package, the rule that
  refuses it, file and line.
- An observed name no package claims is a warning by default and an error by option.
- Example: this repo declares its own package model and checks itself in its tests.
- `./bin/dev build`, `./bin/dev test`, `ganda repo audit` pass.

## Goal (implementer restatement)

Ship a package, `TimeWarp.Muundo.Conformance`, that a test calls with a Ramani package model and a solution path. The call reads the solution, turns each observed project into its assembly name and each namespace into its namespace, and asks `PackageConformance.Check` whether that edge is allowed. A refused edge comes back with the refusing rule and the file and line Muundo already recorded. A name no package claims is a warning unless the caller asks for an error. This repository's tests declare the model for its own packages and run that call on this solution, so a dependency the model does not allow fails the test.

A namespace use whose type comes from a source-only package is a source-package edge: a Depends does not allow it, and a merge does. An include the solution reader left off the graph because the name still contains `$(` stays on the result; a project include fails the check. A missing project, and a project the namespace reader could not compile, fail the check. The assembly name ignores an `AssemblyName` under a condition, a `Choose` branch, or a `Target`. The solution path is the one `SolutionReader` resolves. `TimeWarp.Muundo.Conformance` stays packable and is not a nuget.org package, because `TimeWarp.Ramani.Packages` is on GitHub Packages only. `./bin/dev` asks `gh` for a restore credential only when the command restores.

Acceptance:

- The conformance project references `TimeWarp.Muundo`, `TimeWarp.Muundo.Roslyn`, and `TimeWarp.Ramani.Packages`. The core project and the Roslyn project do not reference Ramani.
- `SolutionConformance.Check` takes a `PackageModelDefinition`, a `.slnx` path or a directory that contains one, and an option for unclaimed names. The directory is resolved by `SolutionReader.Resolve`.
- A project edge is matched on the assembly name (`AssemblyName` in the project file, otherwise the nearest `Directory.Build.props`, otherwise the project file name). A value that contains `$(` is skipped. An `AssemblyName` with a `Condition` on itself or any ancestor, or under a `Target`, `When`, or `Otherwise`, is skipped. A namespace edge is matched on the namespace. A namespace edge with a source-package id is `ObservedDependencyKind.SourcePackage`. A package edge is matched on the package id.
- Each violation line is `{from package} -> {to package} refused by {rule} at {file}:{line}`.
- Unclaimed names are warnings by default and errors when `UnclaimedNamesAreErrors` is set. A missing project, a project the namespace reader could not compile, or an unresolved project include is an error, so a partial read does not look clean. An unresolved package include is reported and does not fail the check.
- This repo's model allows Roslyn to depend on Muundo, and Conformance to depend on Muundo, Roslyn, and `TimeWarp.Ramani.Packages`. Any other claimed edge fails. Fixture solutions prove the file and line, the warning-or-error switch, a missing project, a project that does not compile, a source-package namespace that needs a merge, and a conditional assembly name.
- `TimeWarp.Muundo.Conformance` is not published to nuget.org. A later release push keeps that id on GitHub Packages.
- `./bin/dev` fills the GitHub Packages credential for `build`, `test`, `pack`, and `workflow` only.
- `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass.

## Checklist

- [x] timewarp-ramani 038 released (`TimeWarp.Ramani.Packages` 1.0.0-beta.27)
- [x] Home and run-mode decisions recorded
- [x] Mapping from observed nodes to packages
- [x] Violation report with evidence
- [x] Self-check of this repo
- [ ] PR open, CI green

## Results

`SolutionConformance.Check` reads a `.slnx`, maps a project to its assembly name and a namespace to its name, and returns each refused edge as `{from} -> {to} refused by {rule} at {file}:{line}`. A namespace edge with a source-package id is a source-package edge: a Depends is refused (`PK011`) and a merge is allowed. An unresolved project include, a missing project, and a project that fails to compile are errors. An unresolved package include is reported and does not fail the check. Unclaimed names are warnings unless `UnclaimedNamesAreErrors` is set. This repo's model allows Roslyn to depend on Muundo, and Conformance to depend on Muundo, Roslyn, and `TimeWarp.Ramani.Packages`. `TimeWarp.Muundo.Conformance` is not a nuget.org package.

### How to validate

Smoke: `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs`

Expect: the refused fixture reports `App -> Lib refused by PK010` at `app/app.csproj` and `app/app.cs`; an unclaimed `Lib` is a warning unless the option makes it an error; a source-package namespace is `PK011` under Depends and clean under Merge; a missing `gone/gone.csproj` and a project that does not compile fail the check; `$(DevToolsProject)` fails the check and `$(MuundoUnresolvedFixturePackageId)` does not; a conditional `AssemblyName` is ignored; `ThisRepository_Should_MatchItsPackageModel` passes with no violations.

- `./bin/dev build` — succeeded, 0 warnings, 0 errors
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` — 9 passed
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.read.cs` — 14 passed
- `./bin/dev test` — passed, 35 succeeded, 0 failed: `timewarp-muundo-conformance-tests` 9, `timewarp-muundo-roslyn-tests` 12, `timewarp-muundo-tests` 14
- `ganda repo audit` — pass, 44 passed, 0 failed, 2 warnings (`ci-code-coverage`, `vscode-window-icon`)
- No test file covers `GitHubPackagesRestore`. The dev CLI is a runfile, not a test project. CI does not run a separate test for it.

### Review

- Round 1 (effort 3, roster: general): 1 bug, 4 suggestions, 3 nits, all open. No disposition yet; a fix pass is needed. Ledger: `review/round-1/merged.md`; framework: `review/review-framework.md`.
- Round 2 (effort 3, roster: general): re-verified M1–M8 on the fix delta (8e9dd8a, 6a6c4d9); all fixed, no new findings. Final counts: bug 0 open / 1 fixed, suggestion 0 open / 4 fixed, nit 0 open / 3 fixed, 0 wontfix.
- Disposition: **clean**, 2 rounds, 0 open. Ledger: `review/round-2/merged.md`; disposition: `review/disposition.md`.

## Session

- Created: 42c7c3e9-51a4-407c-89bb-8addc120b167 (2026-11-28), filed from a timewarp-pele session
- Implementation: `TimeWarp.Muundo.Conformance` and this repo's package-model self-check (2026-12-03). Audit warnings `ci-code-coverage` and `vscode-window-icon` were already the repo's.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T02:46:44Z
- Review oracle round 1: general reviewer (claude, model claude-opus-5-5), effort 3, turn cap 200, session id not exposed — 2026-12-03. Open findings M1–M8; fix pass requested.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 53192413-a02b-4336-815a-ab75fa5195a2, max-turns 200, artifacts general.md, merged.md — 2026-12-03T02:50:23Z
- Fix pass (review round 1, M1–M8): source-package namespace edges use `ObservedDependencyKind.SourcePackage`; unresolved project includes fail the check; missing and failed projects are tested; conditional `AssemblyName` values are skipped; `SolutionReader.Resolve` is the one solution path; `TimeWarp.Muundo.Conformance` stays off nuget.org; `gh auth token` runs only for `build`, `test`, `pack`, and `workflow`. The conformance runfile's executable bit was restored after the edit (`runfile-executable`). Audit warnings `ci-code-coverage` and `vscode-window-icon` were already the repo's. (2026-12-03)
- Review oracle round 2: general reviewer (claude, model claude-opus-5-5), effort 3, turn cap 200, session id not exposed — 2026-12-03. Re-verified M1–M8 as fixed; no new findings; disposition clean. Gates were not re-run; the one targeted command was `./bin/dev --help`, to list the commands for the M8 fix.

## Learnings

- Misread (review round 1): the restatement's acceptance replaced the requirement "`./bin/dev build`, `./bin/dev test`, `ganda repo audit` pass" with "`./bin/dev build`, the new test file, and `ganda repo audit` pass". The full `./bin/dev test` gate was dropped, and `## Results` has no record of it (M1).

## Review

- Round 1: Blocked — open M1, M2, M3, M4, M5, M6, M7, M8
- Round 2: Done
## Notes

- Groomed 2026-12-03: blocker cleared, moved to to-do.
- Later, not filed: restate timewarp-architecture TWA0009 (slice isolation) as a package
  model checked this way; a `ganda repo audit` check.
- Home: `source/timewarp-muundo-conformance`, package `TimeWarp.Muundo.Conformance`.
  It references `TimeWarp.Muundo`, `TimeWarp.Muundo.Roslyn`, and
  `TimeWarp.Ramani.Packages` 1.0.0-beta.27. `TimeWarp.Muundo` and
  `TimeWarp.Muundo.Roslyn` do not reference Ramani.
- Run mode: a test helper, `SolutionConformance.Check(definition, solutionPath, options)`.
  A repo calls it from a test that already builds the `PackageModelDefinition`. A dev CLI
  command is not this task. A `ganda repo audit` check stays a later timewarp-ganda task.
- Bound names: a project node is the assembly name. That is the last unconditional
  `AssemblyName` in the project file, else the same element in the nearest
  `Directory.Build.props`, else the project file name. A value that contains `$(` is
  skipped. The project file wins over the props file. A namespace node is the namespace.
  A package node is the package id. `Package.BoundName` is compared ordinally.
  `SourcePackage` is passed as `ObservedDependencyKind.SourcePackage`. A namespace edge
  whose `SourcePackageId` is set is the same kind: a Depends does not allow it, and a
  merge does. Other edges are `Reference`. `tools/dev-cli` is not in `timewarp-muundo.slnx`,
  so this check does not see it.
- An include whose name still contains `$(` is left off the graph and returned on
  `ConformanceCheckResult.UnresolvedReferences`. A project include fails the check. A
  package include is reported and does not, because that text names no package.
- Publish: `TimeWarp.Muundo.Conformance` is packable so the org GitHub Packages feed can
  carry it. It is not a nuget.org package. `TimeWarp.Ramani.Packages` is not on nuget.org,
  and a package listed there cannot depend on one that is not. `TimeWarp.Muundo` and
  `TimeWarp.Muundo.Roslyn` do not reference Ramani, so they can be listed on nuget.org.
  This repo's workflow does not pack or push. A later push leaves `TimeWarp.Muundo.Conformance`
  off nuget.org.
- `TimeWarp.Ramani.Packages` is restored from the `github-timewarp` source in
  `nuget.config`. `./bin/dev` fills `NuGetPackageSourceCredentials_github-timewarp` from
  `gh auth token` when the command is `build`, `test`, `pack`, or `workflow` and CI has
  not set the variable. Other commands do not call `gh`. CI sets that variable from
  `GITHUB_TOKEN` and grants `packages: read`.
- This repo's model binds `TimeWarp.Muundo`, `TimeWarp.Muundo.Roslyn`,
  `TimeWarp.Muundo.Conformance`, and `TimeWarp.Ramani.Packages`. Roslyn may depend on
  Muundo. Conformance may depend on Muundo, Roslyn, and Ramani.Packages. Test projects
  and other package ids are unclaimed warnings.

## Parked

2026-12-03 at merge: PR #3 CI is red; refusing merge. check 'ci' (run 47026416233) concluded failure.

```text
ci	Run CI Pipeline	2026-12-03T03:18:02.3648763Z   Restored /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/tests/timewarp-muundo-roslyn-tests/timewarp-muundo-roslyn-tests.csproj (in 2.27 sec).
ci	Run CI Pipeline	2026-12-03T03:18:02.6049558Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:02.6051331Z   Retrying 'FindPackagesByIdAsync' for source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.ramani.packages/index.json'.
ci	Run CI Pipeline	2026-12-03T03:18:02.6052018Z   Response status code does not indicate success: 403 (Forbidden).
ci	Run CI Pipeline	2026-12-03T03:18:04.4056951Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:04.4058569Z   Retrying 'FindPackagesByIdAsync' for source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.ramani.packages/index.json'.
ci	Run CI Pipeline	2026-12-03T03:18:04.4059300Z   Response status code does not indicate success: 403 (Forbidden).
ci	Run CI Pipeline	2026-12-03T03:18:06.2452303Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:06.2454319Z   Retrying 'FindPackagesByIdAsync' for source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.ramani.packages/index.json'.
ci	Run CI Pipeline	2026-12-03T03:18:06.2455253Z   Response status code does not indicate success: 403 (Forbidden).
ci	Run CI Pipeline	2026-12-03T03:18:08.0454843Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:08.0457876Z   Retrying 'FindPackagesByIdAsync' for source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.ramani.packages/index.json'.
ci	Run CI Pipeline	2026-12-03T03:18:08.0459003Z   Response status code does not indicate success: 403 (Forbidden).
ci	Run CI Pipeline	2026-12-03T03:18:09.8050706Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8053580Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/tests/timewarp-muundo-conformance-tests/timewarp-muundo-conformance-tests.csproj : error NU1301: Failed to retrieve information about 'TimeWarp.Ramani.Packages' from remote source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.ramani.packages/index.json'. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8056600Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/tests/timewarp-muundo-conformance-tests/timewarp-muundo-conformance-tests.csproj : error NU1301:   Response status code does not indicate success: 403 (Forbidden). [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8059246Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj : error NU1301: Failed to retrieve information about 'TimeWarp.Ramani.Packages' from remote source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.ramani.packages/index.json'. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8061898Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj : error NU1301:   Response status code does not indicate success: 403 (Forbidden). [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8394743Z   Failed to restore /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj (in 9.79 sec).
ci	Run CI Pipeline	2026-12-03T03:18:09.8395941Z   Failed to restore /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/tests/timewarp-muundo-conformance-tests/timewarp-muundo-conformance-tests.csproj (in 9.79 sec).
ci	Run CI Pipeline	2026-12-03T03:18:09.8396593Z 
ci	Run CI Pipeline	2026-12-03T03:18:09.8396673Z Build FAILED.
ci	Run CI Pipeline	2026-12-03T03:18:09.8396787Z 
ci	Run CI Pipeline	2026-12-03T03:18:09.8398049Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8400440Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8402872Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8405216Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8407740Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8410041Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8412932Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/tests/timewarp-muundo-conformance-tests/timewarp-muundo-conformance-tests.csproj : error NU1301: Failed to retrieve information about 'TimeWarp.Ramani.Packages' from remote source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.ramani.packages/index.json'. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8415563Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/tests/timewarp-muundo-conformance-tests/timewarp-muundo-conformance-tests.csproj : error NU1301:   Response status code does not indicate success: 403 (Forbidden). [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8418200Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj : error NU1301: Failed to retrieve information about 'TimeWarp.Ramani.Packages' from remote source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.ramani.packages/index.json'. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8420737Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj : error NU1301:   Response status code does not indicate success: 403 (Forbidden). [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T03:18:09.8421895Z     6 Warning(s)
ci	Run CI Pipeline	2026-12-03T03:18:09.8422076Z     2 Error(s)
ci	Run CI Pipeline	2026-12-03T03:18:09.8422178Z 
ci	Run CI Pipeline	2026-12-03T03:18:09.8422281Z Time Elapsed 00:00:10.71
ci	Run CI Pipeline	2026-12-03T03:18:09.8578323Z ^[[31mBuild failed!^[[0m
ci	Run CI Pipeline	2026-12-03T03:18:09.8582541Z ^[[31mBuild failed!^[[0m
ci	Run CI Pipeline	2026-12-03T03:18:10.2059202Z ##[error]Process completed with exit code 1.
```
