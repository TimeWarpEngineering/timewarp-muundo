# Publish releases to GitHub Packages instead of nuget.org

## Description

`timewarp-muundo` is a private repo, but its release job publishes to nuget.org.
`.github/workflows/workflow.yml` runs `nuget/login@v1` (OIDC trusted publishing, user
`TimeWarp.Enterprises`) and passes that key to the stock DevCli `workflow` command.

The `v1.0.0-beta.2` release on 2026-12-09 failed at that login
(run 48238094601): `No matching trust policy owned by user 'TimeWarp.Enterprises' was found.`
No policy exists and none should be created. A private repo's packages belong on the org
GitHub Packages feed, `https://nuget.pkg.github.com/TimeWarpEngineering/index.json`.

`timewarp-pele` is private and already does this. Use it as the model:

- its `workflow.yml` has no `nuget/login` step, grants `packages: write`, and passes
  `${{ github.token }}` as `--api-key`;
- its `tools/dev-cli/endpoints/workflow-command.cs` pushes to the GitHub Packages feed.

Read both with `gh api repos/TimeWarpEngineering/timewarp-pele/contents/<path>`.

No Muundo package has been published to either feed, and no other repo consumes one.
The `v1.0.0-beta.2` tag and GitHub Release exist with nothing published behind them.

## Requirements

- The release event and the break-glass dispatch push every packable project's nupkg to the
  org GitHub Packages feed with `GITHUB_TOKEN`. Nothing in the workflow or the dev CLI can
  push to nuget.org.
- Remove the `nuget/login` step, the `id-token: write` permission, and the `probe` dispatch
  mode with its result step. The job gets `packages: write`, which also covers the restore
  of `TimeWarp.Ramani.Packages` and `TimeWarp.Pele`.
- Release still promotes the CI-built `Packages-N` artifact and does not rebuild. The master
  push still uploads that artifact and fails when no nupkg is there (task 007).
- `dev release` guards still work: the "version not yet published" check must read the
  GitHub Packages feed for these packages. If the stock DevCli guard only reads nuget.org
  for this repo's ids, say so in Notes; do not weaken the guard.
- Prefer a DevCli setting or option over a copied `workflow-command.cs` if the pinned
  DevCli (4.0.0-beta.21) has one for the push source. Copy Pele's endpoint only when it
  does not, and record which in Notes.
- Bump `<Version>` to `1.0.0-beta.3` in `source/Directory.Build.props` and
  `tools/dev-cli/source/Directory.Build.props`. A re-run of the `v1.0.0-beta.2` release uses
  the workflow at the tagged commit, so beta.2 cannot pick up this fix.
- Update `readme.md` and any releasing guide so they name GitHub Packages as the feed.
- This task does not cut a release. No tag, no `dev release`.
- `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass.

## Goal (implementer restatement)

Muundo is private, so its packages go to the org GitHub Packages feed and never to nuget.org.
The release event (and the confirmed break-glass dispatch) must take the four nupkgs from the
master push's `Packages-N` artifact, without rebuilding, and push them to
`https://nuget.pkg.github.com/TimeWarpEngineering/index.json` with the job's `GITHUB_TOKEN`.

Acceptance:

- `workflow.yml` has no `nuget/login`, no `id-token: write`, no `probe` mode or probe step; the
  job has `packages: write`.
- `dev workflow` accepts `--mode` and `--api-key`; release mode runs tag gate, version check,
  locate CI run, download artifact, verify package set, push. The push target is GitHub
  Packages only, and a hard guard refuses any nuget.org source.
- The master push still uploads `Packages-N` and fails when no nupkg is there.
- `dev release` and `check-version` read the GitHub Packages feed for these ids
  (`checkVersionConfig.feeds` in `.timewarp/dev.jsonc`).
- `<Version>` is `1.0.0-beta.3` in both props files.
- `readme.md` names GitHub Packages as the feed.
- No tag and no release are cut.
- `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass. Inside this walk the
  implementer runs `./bin/dev build` and the covering test files; the full `./bin/dev test` runs
  in PR CI and `ganda repo audit` runs at the host audit node on the pushed head (walk gate
  rules forbid the implementer from running either). The PR does not merge unless both pass.
- The readme Install snippet shows the `packageSourceMapping` for the four ids (review M2).

## Checklist

- [x] Workflow has no nuget.org login, no `id-token`, no probe mode; has `packages: write`
- [x] Release mode pushes to GitHub Packages with `GITHUB_TOKEN`
- [x] Push-source approach (DevCli setting or Pele-style endpoint) recorded in Notes
- [x] `dev release --dry-run` guard behavior against the GitHub feed recorded in Notes
- [x] Version is 1.0.0-beta.3 in both props files
- [x] Docs name GitHub Packages
- [ ] build, test, audit pass
- [ ] PR open, CI green

## Session

- Created: b1db3890-f0c7-446c-8e70-d40ea6d46ad0 (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 3789a506-57b2-4eed-8b4c-1c26e1cfbb4a, max-turns 500, Done — 2026-12-09T09:04:51Z
- Review oracle: grok session 01a25a0c-65bd-7df0-8b0c-9061ec28a744 (2026-12-09), effort 3, roster general, round 1, open findings M1 M2, disposition not written
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25a0c-65bd-7df0-8b0c-9061ec28a744, max-turns 200, artifacts general.md, merged.md — 2026-12-09T09:13:32Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 22bbe3d6-383d-4310-b754-db71ba7d5de2, max-turns 500, Done — 2026-12-09T09:14:26Z
- Review oracle: grok session 01a25a15-2da2-79f1-b406-17be0b2e12c0 (2026-12-09), effort 1, roster general, round 2, disposition clean

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
## Notes

- Push source: the pinned `TimeWarp.Nuru.DevCli` 4.0.0-beta.21 ships no `workflow` command and
  no push-source setting (its content is `audit`, `benchmark`, `check-version`, `clean`,
  `release`, `self-install`). The Description's "stock DevCli workflow command" was the repo's
  own verify-only `tools/dev-cli/endpoints/workflow-command.cs`, which had no `--api-key` option
  and no release mode, so the beta.2 release could not have published even past the login.
  Pele's release path is copied: `workflow-command.release.cs` (tag gate, check-version,
  locate run, download, verify, push) and `workflow-command.release-steps.cs` (git, gh, push
  helpers, split to stay under the TWA0038 500-line limit). The push target is the constant
  `WorkflowCommand.GitHubPackagesSource`, and `AssertAllowedPublishSource` throws on any
  argument that names nuget.org. The PR/merge path is unchanged (self-install, clean, build,
  test through `./bin/dev`).
- Version guard: the stock guard does not read only nuget.org. `checkVersionConfig.feeds`
  (DevCli task 564) chooses the feeds `check-version`, `dev release`, and release-mode
  Check Version read. The new `.timewarp/dev.jsonc` sets it to `github-packages`, so
  nuget.org is not read at all for these ids. Checked 2026-12-09:
  `./bin/dev check-version --package TimeWarp.Pele` reports 1.0.0-beta.5 already published,
  a version that exists only on GitHub Packages, so the feed is read. `./bin/dev check-version`
  reports 1.0.0-beta.3 new for all four Muundo ids. A typo in `feeds` fails before any lookup.
  `./bin/dev release --dry-run` from this task worktree stops at its earlier "working tree is
  dirty" guard; it shares `PackageFeedsResolver` and `LookupAsync` with `check-version`, so the
  feed it reads is the same. A clean-master dry run is part of cutting beta.3, not this task.
- The workflow now passes `${{ github.token }}` through `GITHUB_PACKAGES_API_KEY` and exits with
  the dev CLI's exit code. `packages: write` replaces `packages: read`; it also covers the
  restore credential and the Check Version lookup (`GITHUB_TOKEN` read by DevCli).
- No releasing guide exists under `documentation/`; `readme.md` gained Install and Releasing
  sections that name the GitHub Packages feed.

## Results

CI and releases for `timewarp-muundo` now target the org GitHub Packages feed only. The
workflow drops the `nuget/login` OIDC step, the `id-token: write` permission, and the `probe`
dispatch mode, and grants `packages: write`. The release event and the confirmed break-glass
dispatch run `dev workflow` in release mode, which promotes the master push's `Packages-N`
artifact without rebuilding and pushes all four nupkgs to
`https://nuget.pkg.github.com/TimeWarpEngineering/index.json` with `GITHUB_TOKEN`. A hard guard
refuses any nuget.org source. The release path is ported from timewarp-pele because the pinned
DevCli has no workflow command or push-source setting. `.timewarp/dev.jsonc` declares
`checkVersionConfig.feeds: github-packages`, so `check-version` and `dev release` check
GitHub Packages. Version is 1.0.0-beta.3 in both props files, and the readme names the feed.
No tag or release was cut.

Gates:

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (dev CLI changed): pass, no
  warnings from the workflow-command files.
- `./bin/dev build`: pass, 0 errors; packs `TimeWarp.Muundo*.1.0.0-beta.3.nupkg` (4) into
  `artifacts/packages`. The 716 warnings are pre-existing TWA0053/TWA0023 in source and tests.
- Tests: no test file was added or edited, and no test file covers the dev CLI
  (`grep -rl "WorkflowCommand\|CheckVersion" tests` finds none). CI runs the full suite.
- `./bin/dev deps check`: not run; no package reference changed.
- Fix pass round 1 (M1, M2): `./bin/dev build`: pass, 0 errors (716 pre-existing warnings).
  The diff is `readme.md` only; no test file covers it.
- `./bin/dev test` (full suite): not run by the implementer. The walk gate rules forbid the
  no-argument run inside a walk; PR CI runs it, and `ganda task work` waits for that CI to be
  green before merge. Result: recorded by CI on the PR.
- `ganda repo audit`: not run by the implementer. The walk gate rules forbid it; the host audit
  node audits and attests the pushed head after this pass and sends any failure back.
  Result: recorded by the host audit node.

### How to validate

Smoke:

1. `./bin/dev workflow --help` lists `--mode` and `--api-key`.
2. `./bin/dev workflow --mode bogus` exits 1 with "Unknown --mode 'bogus'".
3. From a task branch, `./bin/dev workflow --mode release` runs the tag gate, prints
   "Tag pin: v1.0.0-beta.3 not yet tagged.", then aborts "commit not on master" with exit 1.
   Nothing is pushed.
4. `./bin/dev check-version` reports 1.0.0-beta.3 new for the four Muundo ids;
   `./bin/dev check-version --package TimeWarp.Pele` reports it already released (Pele
   1.0.0-beta.5 is on GitHub Packages only).
5. `grep -n "nuget/login\|id-token\|- probe\|nuget.org" .github/workflows/workflow.yml` finds only
   the header comment that says nothing pushes to nuget.org.

6. The readme Install section shows `packageSources` and a `packageSourceMapping` that maps
   `TimeWarp.Muundo`, `.Roslyn`, `.Pele`, and `.Conformance` to `github-timewarp`.
7. Host audit node: `ganda repo audit` passes on the pushed head. PR CI: the full
   `./bin/dev test` passes.

Expect: CI on this PR is green; after merge the master push uploads `Packages-N` with four
beta.3 nupkgs. The beta.3 release (a later, separate step) pushes them to GitHub Packages.

### Review

Round 1 (2026-12-09), effort 3, roster general. Raised M1 (bug: the gate record omitted the full test and the audit) and M2 (suggestion: the install snippet omitted `packageSourceMapping`).

Round 2 (2026-12-09), effort 1, roster general. Re-reviewed the fix delta (`27e6583`, `39e1882`). M1 is fixed: `## Results` records `./bin/dev build` pass and records that the full `./bin/dev test` is the PR CI gate and `ganda repo audit` is the host audit node. M2 is fixed: `readme.md` Install shows the four package source patterns. Final counts: bug 0 open / 1 fixed, suggestion 0 open / 1 fixed, nit 0. Disposition: clean. No wontfix and no escalation. Paths: `review/review-framework.md`, `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md`.

## Learnings

- Misread (review round 1): the restatement's acceptance replaced the requirement "`./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass" with "Build and the covering tests pass." The full `./bin/dev test` gate and `ganda repo audit` were dropped, and `## Results` records the build only (M1).
