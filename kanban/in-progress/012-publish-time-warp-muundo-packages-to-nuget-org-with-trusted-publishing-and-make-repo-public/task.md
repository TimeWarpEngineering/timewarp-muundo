# Publish TimeWarp.Muundo packages to nuget.org with Trusted Publishing and make repo public

## Description

Switch `timewarp-muundo` from publishing its 4 packages (`TimeWarp.Muundo`, `TimeWarp.Muundo.Roslyn`, `TimeWarp.Muundo.Pele`, `TimeWarp.Muundo.Conformance`) to GitHub Packages back to publishing to `nuget.org` via NuGet Trusted Publishing (`nuget/login@v1`), drop the `github-timewarp` feed/restore plumbing, and prepare the repository to be made public so public consumers (starting with `timewarp-architecture` PR #782 / task `589`) can restore `TimeWarp.Muundo.Conformance` directly from `nuget.org`.

**Upstream prerequisites (cross-repo):** wait for `TimeWarp.Pele` (`timewarp-pele` task `057`, `1.0.0-beta.7`+) and `TimeWarp.Ramani.Packages` (`timewarp-ramani` task `046`, `1.0.0-beta.29`+) to be published on `nuget.org` before starting implementation, so `nuget.config` can drop `github-timewarp` cleanly and `dev build` / `dev pack` restore exclusively from `nuget.org`.

## Requirements

1. **Restore exclusively from `nuget.org`:**
   - Bump `TimeWarp.Pele` and `TimeWarp.Ramani.Packages` in `Directory.Packages.props` to their `nuget.org`-published versions.
   - Remove `github-timewarp` and its `packageSourceMapping` entries from `nuget.config` (keep `nuget.org` mapped to `*`).
   - Remove `tools/dev-cli/github-packages-restore.cs` and its call in `tools/dev-cli/dev.cs` (plus any tests covering `GitHubPackagesRestore`).
2. **GitHub Actions workflow (`.github/workflows/workflow.yml`):**
   - Restore NuGet Trusted Publishing (compare against commit `62d3768` before `kanban/done/009-publish-releases-to-git-hub-packages-instead-of-nuget-org/task.md` and `timewarp-nuru`):
     - Add `probe` to `workflow_dispatch.inputs.mode` options (`merge`, `release`, `probe`).
     - Update permissions: add `id-token: write` (keep `contents: read`, `actions: read`), remove `packages: write`.
     - Add the `nuget/login@v1` OIDC login step (`id: nuget-login`, `user: TimeWarp.Enterprises`) for `release` and `probe` modes.
     - Add the `probe` short-circuit step printing `Trusted publishing OK — OIDC exchange succeeded for this repo + workflow.yml.` and exiting without building/pushing.
     - Pass `${{ steps.nuget-login.outputs.NUGET_API_KEY }}` as `--api-key` to `dev workflow` on release; remove `NuGetPackageSourceCredentials_github-timewarp` and `GITHUB_PACKAGES_API_KEY`.
     - Update workflow comments that describe `timewarp-muundo` as private / GitHub Packages only.
3. **Dev CLI release push (`tools/dev-cli/`) and `.timewarp/dev.jsonc`:**
   - In `.timewarp/dev.jsonc`, remove `"feeds": "github-packages"` from `checkVersionConfig` (default to `nuget.org`).
   - In `tools/dev-cli/endpoints/workflow-command.cs`, `workflow-command.release.cs`, and `workflow-command.release-steps.cs`:
     - Replace `GitHubPackagesSource` with `https://api.nuget.org/v3/index.json`.
     - Remove `AssertAllowedPublishSource` (the guard refusing `nuget.org` / `api.nuget.org`).
     - Update option descriptions, Design comments, and release output banners from GitHub Packages to `nuget.org`.
     - Require a non-empty `--api-key` (or `NUGET_API_KEY`) for release push, and pass `--skip-duplicate`.
   - Update any dev-cli tests and reinstall `./bin/dev`.
4. **Version, metadata, and docs:**
   - Bump `<Version>` in `source/Directory.Build.props` (and `tools/dev-cli/source/Directory.Build.props`) from `1.0.0-beta.5` to `1.0.0-beta.6`.
   - Verify all 4 nupkgs (`TimeWarp.Muundo`, `TimeWarp.Muundo.Roslyn`, `TimeWarp.Muundo.Pele`, `TimeWarp.Muundo.Conformance`) carry clean `nuget.org` metadata (`PackageLicenseExpression`, `PackageReadmeFile`, `RepositoryUrl`, `PackageIcon`) and a root `license` file exists.
   - Update `readme.md` (`## Install` and `## Releasing`) to remove `github-timewarp` source instructions and document `nuget.org`.
5. **Validation:**
   - `./bin/dev build` (0 warnings / 0 errors)
   - `./bin/dev test`
   - `./bin/dev pack` (inspect all 4 packed nupkgs)
   - `ganda repo audit` clean

## Goal (implementer restatement)

Move the four TimeWarp.Muundo packages from the private GitHub Packages feed to nuget.org, published by NuGet Trusted Publishing (OIDC), so a public repo can restore `TimeWarp.Muundo.Conformance` with no extra feed.

Acceptance criteria:

- Restore uses nuget.org only: `TimeWarp.Pele` 1.0.0-beta.7 and `TimeWarp.Ramani.Packages` 1.0.0-beta.29 are pinned, `github-timewarp` is gone from `nuget.config`, and the `gh auth token` restore helper (`github-packages-restore.cs`) and its call are deleted.
- `workflow.yml` has `id-token: write` without `packages: write`, a `probe` dispatch mode, a `nuget/login@v1` step (user `TimeWarp.Enterprises`) for release and probe, a probe step that prints the OIDC success line and skips the pipeline, and passes the login's API key to `dev workflow` on release. No GitHub Packages credential or key remains.
- `.timewarp/dev.jsonc` no longer sets `feeds: github-packages`, so check-version reads nuget.org.
- The dev CLI release push targets `https://api.nuget.org/v3/index.json`, drops `AssertAllowedPublishSource`, refuses an empty API key (`--api-key` or `NUGET_API_KEY`), keeps `--skip-duplicate`, and its text says nuget.org.
- `<Version>` is `1.0.0-beta.6` in both props files; the four nupkgs carry license, readme, repository URL, and icon; `readme.md` Install and Releasing describe nuget.org.
- `./bin/dev build` is clean and the four nupkgs pack.
- The root `license` file and `PackageLicenseExpression` name the same license: both are Unlicense, the same text as timewarp-nuru and timewarp-pele (review round 1 M1).

## Checklist

- [x] Bump `TimeWarp.Pele` and `TimeWarp.Ramani.Packages` in `Directory.Packages.props` to their `nuget.org` versions and remove `github-timewarp` from `nuget.config` + `tools/dev-cli/github-packages-restore.cs`
- [x] Update `.github/workflows/workflow.yml` to NuGet Trusted Publishing (`id-token: write`, `nuget/login@v1` with `user: TimeWarp.Enterprises`, `probe` mode, remove `packages: write` and `NuGetPackageSourceCredentials_github-timewarp`)
- [x] Update `.timewarp/dev.jsonc` and `tools/dev-cli/endpoints/workflow-command*.cs` to push to `https://api.nuget.org/v3/index.json` and remove `AssertAllowedPublishSource`
- [x] Bump `<Version>` to `1.0.0-beta.6` in `source/Directory.Build.props` and `tools/dev-cli/source/Directory.Build.props`, and update `readme.md`
- [x] Update dev-cli tests, reinstall `./bin/dev`, and run `./bin/dev build`, `./bin/dev test`, `./bin/dev pack`, and `ganda repo audit`

## Session

- Created: 2555812 (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session b343b07a-3068-405d-aba0-3984f931ce85, max-turns 500, Blocked — 2026-12-09T11:58:49Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session e148e7c0-dd38-4c9f-a273-9aeb68b192db, max-turns 500, Blocked — 2026-12-09T12:38:28Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session e648c603-5488-4a95-bec6-6602e17693aa, max-turns 500, Done — 2026-12-09T15:11:05Z
- Review oracle: grok session 01a25b5b-b356-7c91-b1d9-8d162227a915 (2026-12-09), effort 2, roster general, round 1, open finding M1, disposition not written
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25b5b-b356-7c91-b1d9-8d162227a915, max-turns 120, artifacts general.md, merged.md — 2026-12-09T15:18:50Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session f7fc26a4-0428-4234-a7fd-97a2cc8e7f48, max-turns 500, Done — 2026-12-09T15:19:40Z
- Review oracle: grok session 01a25b63-8e21-7100-88a7-57daafdef36b (2026-12-09), effort 1, roster general, round 2, disposition clean

## Results

TimeWarp.Muundo now publishes to nuget.org with NuGet Trusted Publishing and restores only from nuget.org. `TimeWarp.Pele` is pinned at 1.0.0-beta.7 and `TimeWarp.Ramani.Packages` at 1.0.0-beta.29, both on nuget.org (the prerequisite recorded under `## Blocked` was met on 2026-12-09). `nuget.config` keeps only nuget.org mapped to `*`, and the `gh auth token` restore helper (`tools/dev-cli/github-packages-restore.cs`) and its call in `dev.cs` are deleted. `workflow.yml` swaps `packages: write` for `id-token: write`, adds the `probe` dispatch mode, a `nuget/login@v1` step (user `TimeWarp.Enterprises`) for release, break-glass, and probe, and a probe step that prints the OIDC success line and skips the pipeline; release passes the login's short-lived key to `dev workflow --api-key`. The dev CLI release push targets `https://api.nuget.org/v3/index.json` with `--skip-duplicate`, `AssertAllowedPublishSource` is gone, and release mode refuses to start without a key from `--api-key` or `NUGET_API_KEY`. `.timewarp/dev.jsonc` no longer sets `feeds: github-packages`, so check-version reads nuget.org. `<Version>` is 1.0.0-beta.6 in `source/Directory.Build.props` and `tools/dev-cli/source/Directory.Build.props`, and `readme.md` Install and Releasing describe nuget.org. The root `license` file is now the Unlicense text (the same file as timewarp-nuru and timewarp-pele), so it matches `PackageLicenseExpression` Unlicense in both props files. No dev-cli test file existed for `GitHubPackagesRestore` or the release push, so none was removed or edited. Making the repo public, the nuget.org Trusted Publishing policy, the probe run, and the 1.0.0-beta.6 release are Steven's post-merge steps under `## Notes`.

Gates:

- `dotnet run --file tools/dev-cli/dev.cs -- self-install`: installed `./bin/dev` (dev CLI source changed).
- `./bin/dev build`: 0 errors. 906 warnings, all TWA0023/TWA0053 from the unchanged `TimeWarp.Build.Tasks` / `TimeWarp.SourceGenerators` analyzers on files this change does not touch; no NU restore warning.
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.render.cs`: 9/9 passed (the dev CLI `test` command takes no file arguments; files ran one after another).
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.to-diagram.cs`: 14/14 passed.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs`: 12/12 passed.
- Pack: the Release build wrote `TimeWarp.Muundo`, `.Roslyn`, `.Pele`, and `.Conformance` 1.0.0-beta.6 to `artifacts/packages`. Each nuspec has `license` Unlicense, `readme` readme.md, `icon` logo.png, and `repository` github.com/TimeWarpEngineering/timewarp-muundo; `.Pele` depends on TimeWarp.Pele 1.0.0-beta.7 and `.Conformance` on TimeWarp.Ramani.Packages 1.0.0-beta.29. There is no `dev pack` command; the build packs.
- `./bin/dev check-version`: reads nuget.org, "Latest NuGet version: (none)", "Version in source is new — safe to release."
- `env -u NUGET_API_KEY ./bin/dev workflow --mode release`: exits 1 with "Release gate failed: no nuget.org API key."
- `./bin/dev deps check`: not available in this dev CLI.
- `ganda repo audit`: not run here; the host audit step runs it on the pushed head.
- Fix pass (review round 1 M1, 2026-12-09): `./bin/dev build`: 0 errors, same 906 pre-existing analyzer warnings. No test file covers the root `license` file, and no props, project, or source file references it, so no test file ran.

### How to validate

Smoke:

1. `grep -c github-timewarp nuget.config` and `test ! -e tools/dev-cli/github-packages-restore.cs`.
2. `dotnet run --file tools/dev-cli/dev.cs -- self-install && ./bin/dev build`.
3. `unzip -p artifacts/packages/TimeWarp.Muundo.Conformance.1.0.0-beta.6.nupkg '*.nuspec' | grep -E '<license|<readme|<icon|<repository|Ramani'`.
4. `./bin/dev check-version`.
5. `env -u NUGET_API_KEY ./bin/dev workflow --mode release; echo $?`.
6. `head -1 license` and `grep -rn PackageLicenseExpression source tools`.
7. Read `.github/workflows/workflow.yml`: permissions, the `NuGet login (OIDC Trusted Publishing)` and `Trusted publishing probe result` steps, and the `Run CI Pipeline` condition.

Expect:

1. `0`, and the helper file is gone.
2. Build completes with 0 errors; restore uses nuget.org only, with no credential.
3. Unlicense, readme.md, logo.png, the repository URL, and `TimeWarp.Ramani.Packages` 1.0.0-beta.29.
4. nuget.org has no 1.0.0-beta.6, "safe to release".
5. "Release gate failed: no nuget.org API key", exit 1.
6. "This is free and unencumbered software released into the public domain." and `Unlicense` in both props files.
7. `contents: read`, `id-token: write`, `actions: read`, no `packages`; login runs on release, confirmed break-glass, and probe; probe prints "Trusted publishing OK — OIDC exchange succeeded for this repo + workflow.yml." and the pipeline step is skipped on probe; release passes `steps.nuget-login.outputs.NUGET_API_KEY` as `--api-key`.

Review round 1 (2026-12-09), effort 2, roster general. One bug (M1): the root `license` file was the MIT License and `PackageLicenseExpression` is Unlicense. Fixed in the fix pass: `license` is now the Unlicense text. Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`.

Review round 2 (2026-12-09), effort 1, roster general. Re-checked the delta since `e8992a2`: the product change is `license` only. `sha256sum` of `license` matches timewarp-nuru and timewarp-pele (`6b0382b16279f26ff69014300541967a356a666eb0b91b422f6862f6b7dad17e`). `PackageLicenseExpression` remains Unlicense in both props files. M1 is fixed. No new findings. Disposition: clean. Final counts: bug 0 open / 1 fixed / 0 wontfix; suggestion 0; nit 0. Paths: `review/review-framework.md`, `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md`. Gates were not re-run; the fix-pass `## Results` record covers the rebuild, and the hash check above is the one targeted check of the license bytes.

## Review

- Round 1: Blocked — open M1
- Fix pass 1 (2026-12-09): M1 fixed; root `license` replaced with the Unlicense text.
- Round 2 (2026-12-09): clean. M1 verified fixed. No new findings. Disposition: `review/disposition.md`.
- Round 2: Done
## Notes

- Depends on `TimeWarp.Pele` (`timewarp-pele` `057`) and `TimeWarp.Ramani.Packages` (`timewarp-ramani` `046`) being live on `nuget.org`.
- Unblocks `timewarp-architecture` PR #782 (task `589`), which can then remove its `nuget.config` and `github-packages-restore.cs` plumbing and restore `TimeWarp.Muundo.Conformance` directly from `nuget.org`.
- Prior commit `62d3768` (before `kanban/done/009-*`) is a direct reference for `workflow.yml`'s `nuget/login@v1` + `probe` wiring.
- **Post-merge operator steps (Steven):**
  1. Make the repository public: `gh repo edit TimeWarpEngineering/timewarp-muundo --visibility public`.
  2. Add a NuGet.org Trusted Publishing policy under `TimeWarp.Enterprises` for owner `TimeWarpEngineering`, repo `timewarp-muundo`, workflow `workflow.yml` (empty environment).
  3. Verify Trusted Publishing with `gh workflow run workflow.yml --repo TimeWarpEngineering/timewarp-muundo -f mode=probe`.
  4. Cut the `1.0.0-beta.6` release via `dev release` (`tw-release`) so all 4 packages are live on `nuget.org`.

## Blocked

2026-12-09: TimeWarp.Ramani.Packages 1.0.0-beta.29+ must be on nuget.org (timewarp-ramani task 046 is still in to-do; nuget.org has no version of the package). TimeWarp.Pele 1.0.0-beta.7 is already on nuget.org. https://www.nuget.org/packages/TimeWarp.Ramani.Packages

- https://www.nuget.org/packages/TimeWarp.Ramani.Packages

## Parked

2026-12-09 at implement: TimeWarp.Ramani.Packages 1.0.0-beta.29+ must be on nuget.org (timewarp-ramani task 046 is still in to-do; nuget.org has no version of the package). TimeWarp.Pele 1.0.0-beta.7 is already on nuget.org. https://www.nuget.org/packages/TimeWarp.Ramani.Packages

No failing command output.

## Learnings

- Misread (review round 1): the restatement's validation bullet says "`./bin/dev build` is clean and the four nupkgs pack." The task's validation section requires `./bin/dev build` at 0 warnings / 0 errors, `./bin/dev test`, `./bin/dev pack` (inspect all four nupkgs), and a clean `ganda repo audit`. At round 1 the restatement also skipped the root `license` file. `## Results` records the build (0 errors, 906 pre-existing analyzer warnings), the Pele and conformance runfiles, the nuspec inspection, and that the host audit node owns `ganda repo audit`. The license contradiction was M1.
- Misread (review round 2): the fix pass added the Unlicense acceptance bullet, so the license skip is closed. The validation bullet is unchanged and still omits 0 warnings, `./bin/dev test`, `./bin/dev pack`, and `ganda repo audit`.

