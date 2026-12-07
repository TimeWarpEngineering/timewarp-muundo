# Master CI packs the nupkgs and uploads them as Packages-N so dev release can find them

## Description

The first release of this repo cannot be cut. Release-pending wave `20261206T211935Z-5dd746`
(reposet `architecture`, 2026-12-06) merged task 006 and then parked at the release:

```
wave: tier 5 timewarp-muundo parked (Release 1.0.0-beta.1 refused: dev release --dry-run
refused: Error: no successful CI run of workflow.yml with a Packages-* artifact exists for
7e125479… Commit 75e9213a… changes Directory.Packages.props (and 2 more), outside kanban/, so
no earlier green run can stand in for it. (still refused after 60 minutes))
```

The wave waited 60 minutes for master CI. Waiting cannot help: the master run for 75e9213a
(run 47704800238, `CI/CD`, push) finished green and uploaded no artifact at all.
`gh api repos/TimeWarpEngineering/timewarp-muundo/actions/runs/47704800238/artifacts` returns
an empty list.

Cause, read from master:

- `.github/workflows/workflow.yml` has an `Upload Artifacts` step that uploads
  `artifacts/packages/*.nupkg` as `Packages-${{ github.run_number }}`.
- Four projects are packable: `timewarp-muundo`, `timewarp-muundo-conformance`,
  `timewarp-muundo-pele`, `timewarp-muundo-roslyn`.
- `tools/dev-cli/endpoints/` has `build`, `test`, `verify-samples` and `workflow` commands and
  no pack. Nothing in `tools/` or the workflow writes to `artifacts/packages`, so the upload
  step finds no file.

The workflow header says "push/PR: verify (and pack if the repo's workflow command packs)".
This repo's workflow command does not pack.

Same fault as timewarp-heroicons 018 and timewarp-multiavatar 016, both merged. Those are the
working examples to copy.

## Goal (implementer restatement)

`dev release` for 1.0.0-beta.1 refuses because the green master push run of `workflow.yml`
uploaded no `Packages-N` artifact: nothing writes `artifacts/packages/*.nupkg`, and the upload
step ignores a missing file. Make the Release build pack the four packable projects
(`TimeWarp.Muundo`, `.Conformance`, `.Pele`, `.Roslyn`) into `artifacts/packages/`, the same
way timewarp-heroicons 018 and timewarp-multiavatar 016 did, and make a green master push
upload them as `Packages-<run number>`, failing when no nupkg is there.

Acceptance:

- `./bin/dev build` (Release) writes exactly four nupkgs to `artifacts/packages/`, version
  `1.0.0-beta.1`. A Debug build does not pack, so it cannot overwrite them.
- The workflow upload runs only on a green push to master and uses `if-no-files-found: error`.
- After merge, the master push run carries `Packages-N` and `dev release --dry-run` passes the
  artifact check (verified after merge, outside this walk).
- The host audit passes on the pushed head.

## Checklist

- [x] The CI pipeline on a master push packs all four packable projects into `artifacts/packages/`
- [ ] A master push run uploads a `Packages-N` artifact holding the four `.nupkg` files
- [ ] `./bin/dev release --dry-run` on master passes the artifact check
- [ ] `ganda repo audit` passes

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven after the release-pending wave parked
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session b561655d-2192-42bb-bc77-66af52c28ae7, max-turns 500, Done — 2026-12-07T14:25:30Z
- Review oracle: grok session 01a250e5-3f5a-7b91-923c-b5b48aac26b6 (2026-12-07), effort 1, roster general, round 1, disposition clean
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a250e5-3f5a-7b91-923c-b5b48aac26b6, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-07T14:30:33Z

## Results

The Release build (`./bin/dev build`, and the build step of `dev workflow` on push) now packs all four libraries, `TimeWarp.Muundo`, `TimeWarp.Muundo.Conformance`, `TimeWarp.Muundo.Pele` and `TimeWarp.Muundo.Roslyn`, into `artifacts/packages/`. `source/Directory.Build.props` sets `PackageOutputPath` to `$(PackagesDirectory)` and turns on `GeneratePackageOnBuild` for Release builds only, so a Debug build of a test project cannot overwrite those packages. In `.github/workflows/workflow.yml`, the `Upload Artifacts` step now runs only on a green push to `master` and uses `if-no-files-found: error`. Pull requests, the dispatch modes and the release event no longer upload. The release event still promotes the merge artifact. The job keeps `actions: read`, because `actions/upload-artifact@v4` uploads with the runner token (timewarp-multiavatar 016). The Design comment in `workflow-command.cs` and the workflow header now describe the pack. This follows timewarp-heroicons 018 and timewarp-multiavatar 016.

Gates:

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (after the comment edit under `tools/dev-cli/`): pass. Installed `bin/dev`.
- `./bin/dev build`: pass, 0 errors. The 716 warnings were already there (TWA0023 and TWA0053 on unchanged files). There are no NU warnings. It wrote four packages to `artifacts/packages/`: `TimeWarp.Muundo.1.0.0-beta.1.nupkg`, `TimeWarp.Muundo.Conformance.1.0.0-beta.1.nupkg`, `TimeWarp.Muundo.Pele.1.0.0-beta.1.nupkg` and `TimeWarp.Muundo.Roslyn.1.0.0-beta.1.nupkg`. Each one holds `lib/net11.0/<assembly>.dll`, `readme.md`, `logo.png` and its nuspec.
- Test files: none were added or edited. No test covers `PackageOutputPath`, `GeneratePackageOnBuild`, the workflow upload or `WorkflowCommand`, so none was run here. The four test projects are csproj suites, not standalone runfiles. CI runs them on the pull request.
- `./bin/dev deps check`: not run. No package reference changed.

Debug check after the Release build: `dotnet build tests/timewarp-muundo-conformance-tests/timewarp-muundo-conformance-tests.csproj -c Debug` succeeded. `sha256sum -c` then showed all four nupkg hashes unchanged.

Two checklist items can only be checked after merge: the master push run uploading `Packages-N`, and `dev release --dry-run` passing the artifact check. The host audit checks `ganda repo audit` on the pushed head.

### Review

Round 1, effort 1, roster general. Counts: bug 0, suggestion 0, nit 0 (open 0, fixed 0, wontfix 0). Disposition: clean. No wontfix and no escalation. The restatement matches the original task, so there is no misread under Learnings. Paths: `review/review-framework.md`, `review/round-1/merged.md`, `review/disposition.md`.

### How to validate

Smoke: `./bin/dev build && ls artifacts/packages/*.nupkg`

Expect: the Release build prints `Successfully created package` for four files under `artifacts/packages/`, all at `1.0.0-beta.1`: `TimeWarp.Muundo`, `TimeWarp.Muundo.Conformance`, `TimeWarp.Muundo.Pele` and `TimeWarp.Muundo.Roslyn`. A later `dotnet build tests/timewarp-muundo-tests/timewarp-muundo-tests.csproj -c Debug` leaves their hashes unchanged. After merge, the master push run of `workflow.yml` uploads `Packages-<run number>` with the four nupkgs (`gh api repos/TimeWarpEngineering/timewarp-muundo/actions/runs/<id>/artifacts` lists it), `dev release --dry-run` for `1.0.0-beta.1` finds that artifact, and `ganda task wave --resume 20261206T211935Z-5dd746` can release.

## Review

- Round 1: Done

## Notes

After this merges, `ganda task wave --resume 20261206T211935Z-5dd746` releases 1.0.0-beta.1.
