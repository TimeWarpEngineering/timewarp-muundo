# Pele adapter that draws an observed graph as a package diagram

## Description

Turn an `ObservedGraph` (task 001) into the model TimeWarp.Pele's package diagram renderer
takes, so what the code references can be seen as a picture. The same Pele renderer draws
the declared rules from Ramani; this adapter supplies the observed side.

The renderer is Pele's own (upstream Pele and Mermaid have no package diagram). It shipped
in `TimeWarp.Pele` 1.0.0-beta.4 (timewarp-pele 048), namespace `TimeWarp.Pele.Diagrams.Package`.

## Depends on

- 001

## Requirements

- New project `source/timewarp-muundo-pele`, package `TimeWarp.Muundo.Pele`, referencing
  `TimeWarp.Muundo` and `TimeWarp.Pele`. Same layout as `timewarp-ramani-classes-pele` in
  timewarp-ramani.
- Nodes become packages, nested by parent. Edges become dependency arrows, styled by kind.
- An overload takes a set of violating (from, to) pairs and marks those edges, so the
  result of `PackageConformance.Check` (timewarp-ramani 038) can be drawn over the observed
  graph. The adapter takes plain pairs and does not reference Ramani.
- Options: leave out NuGet package nodes; collapse namespaces below a depth.
- Tests compare the SVG for the task 001 fixture solutions against committed files.
- `./bin/dev build`, `./bin/dev test`, `ganda repo audit` pass.

## Goal (implementer restatement)

Ship a packable `source/timewarp-muundo-pele` project (`TimeWarp.Muundo.Pele`) that turns an
`ObservedGraph` into the package diagram TimeWarp.Pele 1.0.0-beta.4 draws. The core library
stays free of Pele and Ramani. The adapter takes plain `(from, to)` pairs and does not
reference Ramani.

Acceptance criteria:

- The project references `TimeWarp.Muundo` and `TimeWarp.Pele`, in the same packable shape as
  `timewarp-ramani-classes-pele` (net11.0, AOT analyzers, a central package pin).
- Each node becomes a package. A namespace sits inside the package named by its dotted parent.
  A project sits inside the solution-folder chain named by its parent. A parent that is not
  already a node is added, because Pele rejects a parent id that names no package.
- Each edge becomes a dependency arrow, styled by Muundo's edge kind (mapping in Notes).
  The arrow is observed. An overload takes `ObservedNamePair` values and draws each matching
  edge as a violation.
- `OmitPackageNodes` drops NuGet package nodes and the edges that end at them.
  `NamespaceDepth` draws a namespace deeper than that many segments as the ancestor at that
  depth, and drops an edge whose two ends become the same package.
- Tests render the task 001 fixture solutions that `SolutionReader` can read and compare the
  SVG to committed files.
- `./bin/dev build` and `ganda repo audit` pass, and each new test file passes on its own.

## Checklist

- [x] Pele package diagram renderer released (timewarp-pele 048, `TimeWarp.Pele` 1.0.0-beta.4)
- [x] Adapter project
- [x] Violation overlay
- [x] Options
- [x] SVG fixture tests
- [ ] PR open, CI green

## Session

- Created: 42c7c3e9-51a4-407c-89bb-8addc120b167 (2026-11-28), filed from a timewarp-pele session
- Implementer: grok (2026-12-03). Merged origin/master so the adapter builds on the conformance reader and the GitHub Packages feed. Bumped the central `TimeWarp.SourceGenerators` pin from 1.0.0-beta.17 to 1.0.0-beta.18 so `package-pin-currency` passes.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T04:13:20Z
- Review oracle: claude-opus-5-5 (Claude Code), round 1, effort 3, roster general, session id not exposed to the oracle; disposition accepted-exceptions (0 open) — 2026-12-03
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session cdf23373-8b7c-4c32-ab06-e40a761a5f5d, max-turns 200, artifacts general.md, merged.md, disposition.md — 2026-12-03T04:16:10Z
- Resume (2026-12-03): no product change. Merged `origin/master` (`36fbb43`, land kanban 003). PR #4 run 47034097954 attempt 2 is success after attempt 1's GitHub Packages 403.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T04:29:12Z
- Review oracle: claude-opus-5-5 (Claude Code), round 2, effort 3, roster general, max-turns 200, session id not exposed to the oracle; no new findings, disposition accepted-exceptions (0 open) — 2026-12-03
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 9d850194-7b8b-4f9e-8987-2b765fd67392, max-turns 200, artifacts general.md, merged.md, disposition.md — 2026-12-03T04:30:18Z

## Results

No product change: the adapter is already on this branch. PR #4 CI run 47034097954 attempt 2 restored `TimeWarp.Pele`, built with 0 warnings and 0 errors, and tests passed (pele tests +23). Attempt 1 was the 403 that parked the walk. This pass did not re-run local gates.

`TimeWarp.Muundo.Pele` turns an `ObservedGraph` into a Pele `PackageDiagram` and renders it to SVG. `ObservedPackageDiagram.ToDiagram` and `Render` take the graph, an optional `PackageDiagramOptions`, and an optional set of `ObservedNamePair` violations. The adapter does not reference Ramani.

Nesting follows the node parent: a namespace sits in the package named by its dotted parent, and a project sits in the solution-folder chain (`source`, then `source/app`). A parent that is not already a node is added, because Pele rejects a missing parent id. An id is the node name when that name is unique; a collision is prefixed `project:`, `package:`, `namespace:`, or `folder:`. `OmitPackageNodes` drops NuGet package nodes and edges that end at them. `NamespaceDepth` draws a deeper namespace as the ancestor at that depth and drops an edge whose ends collapse to the same package. A depth below 1 throws. Kind mapping is in Notes. Edges are `Observed`; a pair that matches an edge marks it `Violation`. A pair that matches no edge adds nothing.

`TimeWarp.Pele` 1.0.0-beta.4 is pinned centrally and restored from the private `github-timewarp` feed. The package readme section shows the `Render` call.

### How to validate

Smoke: from this worktree, `./bin/dev build`, then

```bash
dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.to-diagram.cs
dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.render.cs
```

Expect: the build reports 0 warnings and 0 errors. The mapping runfile reports 14 passed (nesting, kind mapping, violation overlay, omit-packages, namespace depth, id collision, and the depth and null throws). The render runfile reports 9 passed and leaves no `*.received.svg` beside the committed snapshots.

Gates:

- `./bin/dev build` — passed, 0 warnings, 0 errors (re-run after the SourceGenerators pin bump).
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.to-diagram.cs` — 14 passed.
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.render.cs` — 9 passed.
- `ganda repo audit` — failed once on `package-pin-currency` (`TimeWarp.SourceGenerators` 1.0.0-beta.17 behind 1.0.0-beta.18). After the pin bump and rebuild: passed, 44 passed, 0 failed, 2 warnings (`ci-code-coverage`, `vscode-window-icon`).
- CI [run 47034097954](https://github.com/TimeWarpEngineering/timewarp-muundo/actions/runs/47034097954) attempt 2 on `15fc5f8` — passed. Build 0 warnings, 0 errors. Test summary Passed. `timewarp-muundo-pele-tests` +23. Attempt 1 on the same run was NU1301 403 restoring `TimeWarp.Pele`.

`./bin/dev test` takes no file arguments in this repo, so the two runfiles were run with `dotnet run --file`. CI runs the full suite.

Evidence boundaries: Proved none. Empirical checks are the two runfiles and the build. Trusted assumptions are the Pele package renderer and the .NET SDK. Out of scope: drawing Ramani's declared rules, and `PackageConformance` itself.

### Review disposition

- Rounds: 2. Roster: general. Effort 3 (budget by diff; 1162 lines in round 1, 1145 in round 2).
- Final counts (round 2): bug 0, suggestion 1 wontfix, nit 0. 0 open.
- Disposition: **accepted-exceptions**. M1 (suggestion): the gate record has no full `./bin/dev test` run. It is wontfix because CI's `workflow` command runs `./bin/dev test` and the walk merges only on green CI. Round 2 confirmed it: CI run 47034097954 attempt 2 on `15fc5f8` ran the full suite and passed (pele tests +23).
- Round 2 reviewed the delta since round 1: audit fix `15fc5f8` (the two pele test runfiles' `#:project` paths now use `$(SourceDirectory)`, as every other runfile does), the master merge, and kanban notes. No new findings. No product code changed after `15fc5f8`.
- No bugs found. The reviewer checked that `PinFont` copies all 20 `RenderOptions` properties of Pele 1.0.0-beta.4 with `ilspycmd -t TimeWarp.Pele.RenderOptions`, and checked the violation, omit-packages, and source-package snapshots by their SVG content.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/round-2/general.md`, `review/round-2/merged.md` (last merged), `review/disposition.md`.

## Learnings

- Misread (review round 1): the Requirements say `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass. The restatement changed the test gate to "each new test file passes on its own" and did not mark the change. A restatement that narrows a gate should say so and why, for example "`./bin/dev test` not run locally; CI runs it". Recorded as M1, wontfix.

## Review

- Round 1: Done
- Round 2: Done
## Notes

- The Requirements were written against the shape discussed 2026-11-28, and the released
  model matches it: `PackageDiagram` holds `PackageNode` (`Id`, `Label`, `ParentId` for
  nesting) and `PackageEdge` (`FromId`, `ToId`, `Kind`, `Status`). `PackageEdgeStatus` is
  `Allowed`, `Observed`, `Violation`: observed edges use `Observed`, the violation overlay
  uses `Violation`.
- `PackageEdgeKind` is the UML set (`Dependency`, `Import`, `Access`, `Merge`), not Muundo's
  edge kinds. Mapping: `ProjectReference` → `Dependency` (one project depends on another),
  `PackageReference` → `Import` (the package's public surface is imported),
  `NamespaceUse` → `Access` (a type use is a private access of names),
  `SourcePackage` → `Merge` (the package's source is compiled into the receiver; UML merge
  points from the receiver to the merged package, which is the direction Muundo records).
  Every edge is `Observed` unless a violation pair names it, and then it is `Violation`.
- Groomed 2026-12-03: blocker cleared, moved to to-do.

## Parked

2026-12-03 resume: cleared. The same run's attempt 2 concluded success: `TimeWarp.Pele` restored, the build reported 0 warnings and 0 errors, and tests passed. https://github.com/TimeWarpEngineering/timewarp-muundo/actions/runs/47034097954

2026-12-03 at merge: PR #4 CI is red; refusing merge. check 'ci' (run 47034097954) concluded failure.

```text
ci	Run CI Pipeline	2026-12-03T04:18:39.1137631Z   Retrying 'FindPackagesByIdAsync' for source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.pele/index.json'.
ci	Run CI Pipeline	2026-12-03T04:18:39.1138169Z   Response status code does not indicate success: 403 (Forbidden).
ci	Run CI Pipeline	2026-12-03T04:18:39.1537993Z   Restored /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj (in 433 ms).
ci	Run CI Pipeline	2026-12-03T04:18:39.1539001Z   Restored /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/tests/timewarp-muundo-conformance-tests/timewarp-muundo-conformance-tests.csproj (in 2.72 sec).
ci	Run CI Pipeline	2026-12-03T04:18:40.8738888Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:40.8740298Z   Retrying 'FindPackagesByIdAsync' for source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.pele/index.json'.
ci	Run CI Pipeline	2026-12-03T04:18:40.8741028Z   Response status code does not indicate success: 403 (Forbidden).
ci	Run CI Pipeline	2026-12-03T04:18:42.6744275Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:42.6745980Z   Retrying 'FindPackagesByIdAsync' for source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.pele/index.json'.
ci	Run CI Pipeline	2026-12-03T04:18:42.6746549Z   Response status code does not indicate success: 403 (Forbidden).
ci	Run CI Pipeline	2026-12-03T04:18:44.4334317Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:44.4335993Z   Retrying 'FindPackagesByIdAsync' for source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.pele/index.json'.
ci	Run CI Pipeline	2026-12-03T04:18:44.4336541Z   Response status code does not indicate success: 403 (Forbidden).
ci	Run CI Pipeline	2026-12-03T04:18:46.2336836Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2340871Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/source/timewarp-muundo-pele/timewarp-muundo-pele.csproj : error NU1301: Failed to retrieve information about 'TimeWarp.Pele' from remote source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.pele/index.json'. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2344289Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/source/timewarp-muundo-pele/timewarp-muundo-pele.csproj : error NU1301:   Response status code does not indicate success: 403 (Forbidden). [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2347231Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/tests/timewarp-muundo-pele-tests/timewarp-muundo-pele-tests.csproj : error NU1301: Failed to retrieve information about 'TimeWarp.Pele' from remote source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.pele/index.json'. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2350140Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/tests/timewarp-muundo-pele-tests/timewarp-muundo-pele-tests.csproj : error NU1301:   Response status code does not indicate success: 403 (Forbidden). [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2731945Z   Failed to restore /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/source/timewarp-muundo-pele/timewarp-muundo-pele.csproj (in 9.82 sec).
ci	Run CI Pipeline	2026-12-03T04:18:46.2733557Z   Failed to restore /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/tests/timewarp-muundo-pele-tests/timewarp-muundo-pele-tests.csproj (in 9.82 sec).
ci	Run CI Pipeline	2026-12-03T04:18:46.2902439Z 
ci	Run CI Pipeline	2026-12-03T04:18:46.2903929Z Build FAILED.
ci	Run CI Pipeline	2026-12-03T04:18:46.2904338Z 
ci	Run CI Pipeline	2026-12-03T04:18:46.2905913Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2908824Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2911218Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2914996Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2918171Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2921185Z /home/runner/actions-runner/_work/_tool/dotnet/sdk/11.0.100-rc.3.26522.148/NuGet.targets(200,5): warning : Your request could not be authenticated by the GitHub Packages service. Please ensure your access token is valid and has the appropriate scopes configured. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2924592Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/source/timewarp-muundo-pele/timewarp-muundo-pele.csproj : error NU1301: Failed to retrieve information about 'TimeWarp.Pele' from remote source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.pele/index.json'. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2927503Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/source/timewarp-muundo-pele/timewarp-muundo-pele.csproj : error NU1301:   Response status code does not indicate success: 403 (Forbidden). [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2930557Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/tests/timewarp-muundo-pele-tests/timewarp-muundo-pele-tests.csproj : error NU1301: Failed to retrieve information about 'TimeWarp.Pele' from remote source 'https://nuget.pkg.github.com/TimeWarpEngineering/download/timewarp.pele/index.json'. [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2933426Z /home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/tests/timewarp-muundo-pele-tests/timewarp-muundo-pele-tests.csproj : error NU1301:   Response status code does not indicate success: 403 (Forbidden). [/home/runner/actions-runner/_work/timewarp-muundo/timewarp-muundo/timewarp-muundo.slnx]
ci	Run CI Pipeline	2026-12-03T04:18:46.2934725Z     6 Warning(s)
ci	Run CI Pipeline	2026-12-03T04:18:46.2935211Z     2 Error(s)
ci	Run CI Pipeline	2026-12-03T04:18:46.2935410Z 
ci	Run CI Pipeline	2026-12-03T04:18:46.2935546Z Time Elapsed 00:00:10.85
ci	Run CI Pipeline	2026-12-03T04:18:46.3176191Z ^[[31mBuild failed!^[[0m
ci	Run CI Pipeline	2026-12-03T04:18:46.4063282Z ^[[31mBuild failed!^[[0m
ci	Run CI Pipeline	2026-12-03T04:18:47.0293187Z ##[error]Process completed with exit code 1.
```
